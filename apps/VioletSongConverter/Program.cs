// Violet Song Converter — version 1.5.4
//   1.5.4  Set silence on selected songs (Violet, Dec 13 2026): a "Silence at the start and end" section under the song list,
//          before (1 s) and after (2 s), 0 to 5 s. For each checked song the silence it has now is cut off at both ends
//          (AudioClip.SoundBounds, the Auto-trim level, a 10 ms fade at each cut), then the new amount is added, so every
//          song ends up with exactly that much. Songs already within 0.1 s of it are skipped. Saved like the editor's
//          Replace song in mod: a new file name, a 7-day backup, Restore backup undoes it.
//   1.5.3  An edited song is saved under a new file name ("... (edit 2).scd") and its entry in the mod's lists is pointed
//          at it (SongReplacer.PutAsNewFile, ModLists.Repoint); Restore backup does the same (SongBackups.RestoreAsNewFile),
//          and the backup follows the song (SongBackups.Rekey). The game kept playing a song changed in place from
//          memory (Violet, Dec 9 2026: neither another song nor another emote cleared it, only time). The old file is
//          deleted at once with the game closed, else at the next start with it closed (Superseded). Nothing in the mod
//          changes until the new file is written and read back. Shrink still writes in place. Needs Violet Music
//          Player 1.19.3, which has Penumbra reload the songs mod when its lists change.
//   1.5.2  Add silence in the song editor (Violet, Dec 9 2026: Suno songs start and end right on a note, which is a problem
//          for playing them by hand in Solo): "Add silence before (s)" (0) and "after (s)" (2 by default), 0 to 5 s, added
//          when the song is saved (NAudio OffsetSampleProvider around the trimmed range); the length label and the
//          Replace question include it.
//   1.5.1  After Replace song in mod or Restore backup, the status line says to play a different song first if the game is
//          running (SongReplacer.GameNote): the game keeps the song it last played in memory under the same file, so the
//          change is heard once another song has played; restart only if it still plays the old one (Violet, Dec 9 2026).
//   1.5.0  Finds the songs in [Violet] Music Solo Player Songs, where Violet Music Player 1.19.0 keeps them (the music mod
//          next, for copies set up before that); the window says Songs mod folder. The clean-up after Soundy looks in both
//          mods: the songs mod and the music mod (FindMusicModFolder), and so does Remove unused files.
//   1.4.0  Cleans up after Soundy (Violet, Dec 8 2026). Soundy's Select All in Animation Mapping saves edited copies of the
//          music mod's animations in soundy\paps and points the mod at them. When the app opens: if the mod still uses such
//          copies, a box says to press Repair the music mod in Violet Music Player (1.18.13) first, and nothing is removed;
//          if copies are left that nothing uses (after a repair), a box offers to remove them and says how much space that
//          frees. Remove unused files includes those unused copies too. Same 7-day backups and Put back removed files.
//   1.3.2  Wording only (Violet, Dec 3 2026): the window and the README say check and checkbox, not tick and tick box.
//   1.3.1  Edit song and Restore backup work only on the highlighted song (before, with nothing highlighted, Edit
//          opened the one ticked song). The note beside them names the highlighted song and says tick boxes are
//          only for Shrink.
//   1.3.0  Replace song in mod: the editor puts the trimmed song straight back in the music mod, in place of the
//          old one (no MP3 or Soundy step). Songs are saved at about 192 kbps (no quality choice), much smaller
//          than Soundy's ~500 kbps. The old song is backed up first and the backup is kept for 7 days after the last
//          replace, then deleted automatically. Restore backup (main window) puts it back; greyed out with no backup.
//          Shrink selected songs replaces Convert to MP3: re-saves the ticked songs smaller, in place (same backups);
//          songs already small are skipped. A Size column shows each song's size. MP3 saving is removed completely
//          (bulk and the editor's Save as MP3): adding music is Soundy's job; this app only edits songs in place.
//          Ticking songs works at larger text sizes: the whole drawn tick box takes the click.
//          Remove unused files: takes out song files no group uses (old copies Soundy leaves behind), kept as 7-day
//          backups; Put back removed files brings them back. Biggest first button. Drop-downs fit at large text and
//          no longer change on a mouse-wheel scroll.
//   1.2.0  The Violet Music Player look: violet header, headings, buttons, song list and progress bar; dark window.
//          Finds the music mod as [Violet] Music Solo Player (its new name) or [Violet] Music Mod.
//          Bigger text: follows Windows' Text size (Accessibility), plus a Text size list in the header (100-250%,
//          shared with Violet Song Check). The whole layout grows with the text, and windows stay on screen.
//   1.1.0  Song editor: play a song, set its start and end, fade in/out, save the trimmed song as MP3.
// Shrinks and trims the songs in [Violet] Music Solo Player (FFXIV .scd files).

namespace VioletSongConverter;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        // Changing the header's Text size closes the window; it opens again here at the new size.
        do
        {
            VioletTheme.ReopenRequested = false;
            VioletTheme.LoadScale();
            Application.Run(new MainForm());
        } while (VioletTheme.ReopenRequested);
    }
}
