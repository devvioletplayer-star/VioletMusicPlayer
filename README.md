# Violet Music Player

A Dalamud plugin for FINAL FANTASY XIV. Your character performs songs on the keyboard, guitar or violin,
one after another in shuffled order, and the same songs can play as background music or as a shared
playlist in a house.

One link installs everything. The plugin creates its own two Penumbra mods the first time you open it:
**[Violet] Music Solo Player** (the instruments, kept up to date with every plugin update) and
**[Violet] Music Solo Player Songs** (your songs).

📖 **[User guide (PDF)](Violet%20Music%20Player%20-%20User%20Guide.pdf)**: step-by-step instructions for everything below.

🎬 **[Feature tour](https://devvioletplayer-star.github.io/VioletMusicPlayer/)**: a slideshow of everything the plugin does.

## What it does

| Part | What it does |
|---|---|
| **Perform** | Picks a song, selects it in Penumbra and performs the matching instrument emote, then moves on to the next. Filter by instrument or song group; leave songs out or delete them. |
| **Sing** | Songs from a group with Voice in its name are sung on the guitar or the keyboard: a microphone sized to your character, and a singing mouth for every race. Needs the emotes Cheer On: Bright and Cheer Wave: Violet. |
| **Background music** | The plugin plays your songs itself, whole and back to back, inside houses or everywhere, at its own volume. Only you hear it. |
| **House music packs** | A playlist for one house. Everyone who has the pack hears the same song at the same moment in that house. Its volume is separate from background music. |
| **Organize** | Rename song groups and songs, move songs between groups, restore a backup. |

Songs are your own: add them to **[Violet] Music Solo Player Songs** with **Soundy**. That mod holds only your songs and
one animation Soundy needs (already checked in Soundy's Animation Mapping), so nothing in Soundy can break the
instruments. A song added to the music mod by mistake is moved over by the plugin, which also repairs anything Soundy
changed there.

## Requirements

- Five emotes learned by your character: Cheer On: Blue (guitar), Cheer Wave: Yellow (keyboard), Cheer Jump: Red
  (violin), and for singing Cheer On: Bright and Cheer Wave: Violet. Plugins that let you use emotes you haven't
  learned, such as Encore, don't work.
- [XIVLauncher](https://goatcorp.github.io/) with Dalamud
- [Penumbra](https://github.com/xivdev/Penumbra)
- Soundy, a separate plugin by another author, to add songs. Add this link under **Custom Plugin Repositories**
  (`/xlsettings`, **Experimental**) and install **Soundy** from `/xlplugins`:
  ```
  https://raw.githubusercontent.com/lnjanos/peepingtim/refs/heads/master/SamplePlugin/yuck.json
  ```

The plugin's **Help** tab opens the user guide and the companion apps' downloads, and has a button that copies
Soundy's link.

## Installing

1. In game, type `/xlsettings` and open the **Experimental** tab.
2. Under **Custom Plugin Repositories**, add this link, check the box next to it, and click **Save and Close**:
   ```
   https://raw.githubusercontent.com/devvioletplayer-star/VioletMusicPlayer/main/repo.json
   ```
3. Type `/xlplugins`, search for **Violet Music Player**, and click **Install**.

If you tested an earlier build as a dev plugin, remove it first (`/xlsettings`, **Experimental**, **Dev Plugin Locations**)
and restart the game. Two copies of the plugin get in each other's way.

Updates arrive through Dalamud like any other plugin.

## First run

After you log in, the Violet Music Player window opens on **Set up the music mod**:

- **Create the music mod**: adds [Violet] Music Solo Player (about 130 MB: the instruments and the singing) and the
  empty songs mod to your Penumbra mod folder and turns them on for your character. Nothing you already have is changed.
- **I already have it**: lists your Penumbra mods with a search box. Pick the music mod, for example after
  renaming it. A mod that is not the music mod is refused.

The music mod has two tabs in Penumbra. **Performance** holds the Look Around and Laptop checkboxes. **Instruments**
holds the Guitar, Keyboard and Violin lists and the Microphone Size list: open it once and pick
your race or size in each guitar, keyboard and violin list (the plugin sets the microphone's size by itself).
Every instrument has a laptop for its backing tracks (on an arm on the keyboard; on a speaker at your right with the
guitar and the violin), and the Laptop checkbox opens or closes it. Then add songs with Soundy into
**[Violet] Music Solo Player Songs** (Soundy's **Change Mod**), in song groups named after their instrument (for
example "Keyboard Covers"). Already have songs in the music mod? Plugin 1.19.0 moves them into the songs mod by itself,
with a backup first.

**Never delete either mod.** If one is deleted anyway, the plugin puts it back by itself and opens its Help tab with a
note. Your songs come back too: the plugin keeps a safety copy of the songs mod in a folder named
**Violet Music Song Safety** next to your Penumbra mods folder (on the same drive it takes no extra space). Don't
delete that folder either.

## Quick start

1. Type `/vmusic` to open the window, or `/vmusic start` to perform straight away. `/vmusic stop` stops.
2. `/vmusic help` lists every chat command. Everything is also in the window.
3. The plugin tells you a lot in chat. **Chat** in the window's header chooses how much: **All** (everything),
   **Mode** (only when performing starts or stops, and when a house music pack starts) or **None**. Errors, notes
   about a permanent delete and answers to commands you type are always shown. By chat: `/vmusic chat all`,
   `/vmusic chat mode` or `/vmusic chat none`.

## Backups

Every change made on the Organize page, and every update the plugin makes to either mod, saves a backup first
(Organize, **Backups** tab). A song removed with **Delete** is held in the plugin's `removed songs` folder. Both are
kept for 7 days and are then deleted for good the next time the plugin starts.

## Companion apps

Two Windows programs check and tidy your songs. They need no install and no game running:
download, put them anywhere and double-click. Sections 3 and 4 of the user guide explain both.

**Their source is in this repository, in [`apps`](apps), and the downloads below are built from it by GitHub**, not
uploaded from a PC. The [release page](https://github.com/devvioletplayer-star/VioletMusicPlayer/releases/tag/apps-check-1.2.0-converter-1.5.4)
names the commit, links to the build log and lists each file's SHA-256, and [`apps/README.md`](apps/README.md)
says how to check a download against it.

The apps are not code-signed, so expect two warnings. Both are normal for a small program from a new publisher:

- **When downloading:** your browser may say the file "isn't commonly downloaded" and hold it back. In the browser's
  downloads list, click the three dots (**...**) beside the file and choose **Keep**. If it asks again, open the
  choice that offers **Delete** and pick **Save** (or **Keep anyway**) instead. The wording differs a little from
  browser to browser.
- **When running it the first time:** Windows may warn about an unknown publisher. Click **More info**, then
  **Run anyway**.

| App | What it does | Download | Source |
|---|---|---|---|
| **Violet Song Check** 1.2.0 | Listens to every song and lists the ones with long silences, talking or a second song on the end. | [VioletSongCheck.exe](https://github.com/devvioletplayer-star/VioletMusicPlayer/releases/download/apps-check-1.2.0-converter-1.5.4/VioletSongCheck.exe) | [apps/VioletSongCheck](apps/VioletSongCheck) |
| **Violet Song Converter** 1.5.4 | Trims a song (and can add silence at its ends) and puts the fixed copy back in the mod, gives many songs the same silence at their start and end at once, can shrink songs to save space, and cleans up after Soundy. | [VioletSongConverter.exe](https://github.com/devvioletplayer-star/VioletMusicPlayer/releases/download/apps-check-1.2.0-converter-1.5.4/VioletSongConverter.exe) | [apps/VioletSongConverter](apps/VioletSongConverter) |

They need Windows 10 or 11 (64-bit) and [Violet] Music Solo Player Songs, but not the game, Dalamud or the plugin.
Versions before Song Check 1.2.0 and Converter 1.5.0 look for the songs in the music mod, so get these with plugin 1.19.0.

## Third-party notices

The plugin's download includes libraries written by other people. Their licences and copyright notices are in
[THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
