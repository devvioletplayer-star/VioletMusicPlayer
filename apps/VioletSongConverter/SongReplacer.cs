using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using NAudio.Wave;

namespace VioletSongConverter;

/// <summary>
/// Replaces a song in the mod with new audio: encodes it (Ogg Vorbis), wraps it in the song's own .scd, backs the old
/// song up (kept a week), writes the new one and checks that it reads back.
///
/// 1.5.3 (Violet, Dec 9 2026): an EDITED song is saved under a NEW file name ("... (edit 2).scd") and the song's entry in
/// the mod's lists is pointed at it (<see cref="ModLists.Repoint"/>). The game keeps a song it has played in memory
/// under its file path, and in Violet's test neither playing another song nor another emote made it let go (only time
/// did), so a song changed in place kept playing the old way. A new path is a file the game has never loaded. Violet
/// Music Player 1.19.3 asks Penumbra to reload the songs mod when its lists change, so the new file is used at once.
/// The old file is deleted straight away when the game isn't running (the backup holds it); otherwise it is listed and
/// deleted the next time the app starts with the game closed (<see cref="Superseded"/>), since Penumbra may still be
/// reading it until it reloads. Nothing in the mod changes until the new file has been written and read back.
/// Shrink selected songs still writes in place: a shrunk song sounds the same, so the old copy in memory doesn't matter.
/// </summary>
public static class SongReplacer
{
    public sealed record Result(long OldSize, long NewSize, string NewPath);

    /// <summary>What the app says after a song is changed (1.5.3: nothing to do in the game with Violet Music Player
    /// 1.19.3 or later).</summary>
    public const string GameNote = "Violet Music Player (1.19.3 or later) picks up the change by itself within a few seconds: the song plays the new way the next time it starts.";

    /// <param name="newFile">True for an edit (the editor's Replace song in mod): the new song gets a new file name.
    /// False writes in place (Shrink selected songs).</param>
    public static Result Replace(SongEntry song, ISampleProvider audio, long frames,
        IProgress<double>? encoding = null, IProgress<string>? steps = null, bool newFile = false)
    {
        var path = song.FilePath;
        var rate = audio.WaveFormat.SampleRate;
        var old = File.ReadAllBytes(path);
        var ogg = OggEncoder.Encode(audio, frames, encoding);
        var bytes = ScdWriter.Rebuild(old, ogg); // checks the old file's layout before anything is changed

        steps?.Report("Saving the backup and the new song…");
        var madeBackup = SongBackups.Find(path) == null;
        SongBackups.Prepare(song, old);

        if (newFile)
        {
            string target;
            try
            {
                target = PutAsNewFile(path, bytes, frames, rate, steps);
            }
            catch
            {
                if (madeBackup) SongBackups.Delete(path); // the mod is unchanged, so this backup isn't needed
                throw;
            }
            SongBackups.Rekey(path, target); // the backup follows the song to its new name
            Superseded.Retire(path);
            return new Result(old.Length, bytes.Length, target);
        }

        var unchanged = true; // true while the song in the mod is still the old one
        try
        {
            SongFile.Write(path, bytes);
            unchanged = false;
            steps?.Report("Checking the new song…");
            if (!ReadsBack(path, frames, rate))
            {
                SongFile.Write(path, old);
                unchanged = true;
                throw new InvalidDataException("the new song didn't read back correctly, so the old song was put back");
            }
        }
        catch
        {
            // Keep the backup unless the song is certainly unchanged (then it isn't needed).
            if (madeBackup && unchanged) SongBackups.Delete(path);
            throw;
        }
        return new Result(old.Length, bytes.Length, path);
    }

    /// <summary>
    /// Writes <paramref name="bytes"/> as a new song file next to <paramref name="path"/> (<see cref="NewName"/>), checks
    /// it reads back (when <paramref name="frames"/> is given), then points the mod's lists at it. If any step fails the
    /// new file is removed and the mod is as it was. Returns the new file's path.
    /// </summary>
    public static string PutAsNewFile(string path, byte[] bytes, long? frames, int rate, IProgress<string>? steps)
    {
        var target = NewName(path);
        SongFile.Write(target, bytes);
        try
        {
            steps?.Report("Checking the new song…");
            if (frames != null && !ReadsBack(target, frames.Value, rate))
                throw new InvalidDataException("the new song didn't read back correctly, so the mod wasn't changed");
            steps?.Report("Pointing the song at its new file…");
            ModLists.Repoint(path, target);
        }
        catch
        {
            try { File.Delete(target); } catch { /* ignore */ }
            throw;
        }
        return target;
    }

    /// <summary>"Song_123.scd" becomes "Song_123 (edit 2).scd", then "(edit 3)" and so on: the first name not in use.</summary>
    public static string NewName(string path)
    {
        var dir = Path.GetDirectoryName(path)!;
        var stem = Regex.Replace(Path.GetFileNameWithoutExtension(path), @" \(edit \d+\)$", string.Empty);
        var ext = Path.GetExtension(path);
        for (var n = 2; ; n++)
        {
            var candidate = Path.Combine(dir, $"{stem} (edit {n}){ext}");
            if (!File.Exists(candidate) && !string.Equals(candidate, path, StringComparison.OrdinalIgnoreCase)) return candidate;
        }
    }

    /// <summary>True if the song file opens and plays to (about) the expected length.</summary>
    private static bool ReadsBack(string path, long expectedFrames, int rate)
    {
        try
        {
            var (samples, owner) = ScdAudio.Open(path);
            using (owner)
            {
                var channels = samples.WaveFormat.Channels;
                var buffer = new float[rate * channels];
                long total = 0;
                int n;
                while ((n = samples.Read(buffer, 0, buffer.Length)) > 0) total += n;
                return Math.Abs(total / channels - expectedFrames) <= rate / 10;
            }
        }
        catch
        {
            return false;
        }
    }

    public static string Mb(long bytes) => $"{bytes / 1048576.0:0.0} MB";
}

/// <summary>
/// The mod's lists (meta.json, default_mod.json, group_*.json): where a song's entry says which file it plays (1.5.3).
/// </summary>
public static class ModLists
{
    /// <summary>The mod folder a song file is in: the nearest folder above it with a meta.json.</summary>
    public static string ModFolderOf(string songPath)
    {
        var dir = Path.GetDirectoryName(Path.GetFullPath(songPath));
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir, "meta.json"))) return dir;
            dir = Path.GetDirectoryName(dir);
        }
        throw new InvalidDataException("the song isn't inside a Penumbra mod (no meta.json above it)");
    }

    private static List<string> ListFiles(string modFolder)
    {
        var files = new List<string> { Path.Combine(modFolder, "meta.json"), Path.Combine(modFolder, "default_mod.json") };
        files.AddRange(Directory.GetFiles(modFolder, "group_*.json"));
        return files.Where(File.Exists).ToList();
    }

    private static readonly JsonSerializerOptions Relaxed = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>
    /// Every entry that plays <paramref name="oldPath"/> plays <paramref name="newPath"/> instead. Only those values change:
    /// each is replaced as written in the file (same folder spelling and separators), so the rest of every file stays
    /// byte for byte as it was. Throws if no entry plays the old file.
    /// </summary>
    public static void Repoint(string oldPath, string newPath)
    {
        var modFolder = ModFolderOf(oldPath);
        var oldFull = Path.GetFullPath(oldPath);
        var newName = Path.GetFileName(newPath);
        var changed = 0;
        foreach (var file in ListFiles(modFolder))
        {
            var raw = File.ReadAllBytes(file);
            var bom = raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF;
            var text = Encoding.UTF8.GetString(raw, bom ? 3 : 0, raw.Length - (bom ? 3 : 0));

            // The values to change, as written in the file (raw JSON token -> its text).
            var found = new Dictionary<string, string>(StringComparer.Ordinal);
            using (var doc = JsonDocument.Parse(text)) Collect(doc.RootElement, modFolder, oldFull, found);
            if (found.Count == 0) continue;

            foreach (var (token, value) in found)
            {
                var cut = Math.Max(value.LastIndexOf('\\'), value.LastIndexOf('/'));
                var newValue = value[..(cut + 1)] + newName;
                text = text.Replace(token, JsonSerializer.Serialize(newValue, Relaxed), StringComparison.Ordinal);
            }
            var bytes = Encoding.UTF8.GetBytes(text);
            SongFile.Write(file, bom ? new byte[] { 0xEF, 0xBB, 0xBF }.Concat(bytes).ToArray() : bytes);
            changed += found.Count;
        }
        if (changed == 0) throw new InvalidDataException("no entry in the mod plays this song's file, so it wasn't changed");
    }

    /// <summary>True when an entry of the mod plays <paramref name="path"/>. True too when the lists can't be read, so a
    /// file is never deleted by mistake.</summary>
    public static bool IsUsed(string path)
    {
        try
        {
            var modFolder = ModFolderOf(path);
            var full = Path.GetFullPath(path);
            foreach (var file in ListFiles(modFolder))
            {
                var found = new Dictionary<string, string>(StringComparer.Ordinal);
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                Collect(doc.RootElement, modFolder, full, found);
                if (found.Count > 0) return true;
            }
            return false;
        }
        catch
        {
            return true;
        }
    }

    /// <summary>Every string value in a "Files" object (anywhere in the JSON) that points at <paramref name="full"/>.</summary>
    private static void Collect(JsonElement e, string modFolder, string full, Dictionary<string, string> found)
    {
        switch (e.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var p in e.EnumerateObject())
                {
                    if (p.NameEquals("Files") && p.Value.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var f in p.Value.EnumerateObject())
                        {
                            if (f.Value.ValueKind != JsonValueKind.String) continue;
                            var v = f.Value.GetString();
                            if (string.IsNullOrEmpty(v)) continue;
                            var target = Path.GetFullPath(Path.Combine(modFolder,
                                v.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar)));
                            if (string.Equals(target, full, StringComparison.OrdinalIgnoreCase)) found[f.Value.GetRawText()] = v;
                        }
                    }
                    else Collect(p.Value, modFolder, full, found);
                }
                break;
            case JsonValueKind.Array:
                foreach (var item in e.EnumerateArray()) Collect(item, modFolder, full, found);
                break;
        }
    }
}

/// <summary>
/// Old song files an edit replaced (1.5.3). Deleted at once when the game isn't running; otherwise listed, one path a
/// line, in %AppData%\Violet\Song backups\superseded files.txt, and deleted the next time the app starts with the game
/// closed, and only if no entry of the mod plays them by then. Their content is in the song's backup either way.
/// </summary>
public static class Superseded
{
    private static string ListFile => Path.Combine(SongBackups.Folder, "superseded files.txt");

    private static bool GameRunning()
    {
        try { return Process.GetProcessesByName("ffxiv_dx11").Length > 0; }
        catch { return true; } // can't tell: wait
    }

    public static void Retire(string oldPath)
    {
        if (!File.Exists(oldPath)) return;
        if (!GameRunning() && !ModLists.IsUsed(oldPath))
        {
            try { File.Delete(oldPath); return; }
            catch { /* listed below */ }
        }
        var list = Load();
        if (!list.Contains(oldPath, StringComparer.OrdinalIgnoreCase)) list.Add(oldPath);
        Save(list);
    }

    /// <summary>Called when the app starts: deletes the listed files if the game is closed and nothing plays them.</summary>
    public static void CleanUp()
    {
        try
        {
            var list = Load();
            if (list.Count == 0 || GameRunning()) return;
            var left = new List<string>();
            foreach (var path in list)
            {
                if (!File.Exists(path)) continue;
                if (ModLists.IsUsed(path)) continue; // something plays it again: keep it, and stop tracking it
                try { File.Delete(path); }
                catch { left.Add(path); }
            }
            Save(left);
        }
        catch
        {
            // not important: the next start tries again
        }
    }

    private static List<string> Load()
    {
        try
        {
            return File.Exists(ListFile)
                ? File.ReadAllLines(ListFile).Where(l => !string.IsNullOrWhiteSpace(l)).ToList()
                : new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }

    private static void Save(List<string> list)
    {
        Directory.CreateDirectory(SongBackups.Folder);
        File.WriteAllLines(ListFile, list);
    }
}
