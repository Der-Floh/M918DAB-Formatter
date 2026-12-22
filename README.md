# <img src="M918DAB-Formatter/Resources/Kenwood-HiFi-Icon.png" width="32" height="32" alt=""> M-918DAB Formatter

A small Windows tool that gets USB sticks ready for the **Kenwood M-918DAB** micro hi-fi system. It fixes the order in which the unit plays your files, and it cuts long recordings like audiobooks into short tracks.

Other car stereos and hi-fis that play USB sticks in directory order should benefit too, but the M-918DAB is what it's built for. Despite the name, it never formats or wipes your drive.

<p align="center">
  <img src="Assets/Example-FileSorter.png" alt="File sorter showing a stick with folders that are out of order" width="49%">
  <img src="Assets/Example-AudioSplitter.png" alt="Audio splitter with the chapters of an audiobook" width="49%">
</p>

## Why?

**Playback order.** The M-918DAB doesn't sort the files on a USB stick by name. It plays them in the order their entries appear in the stick's FAT directory tables, and that order depends on how the files were copied and on everything you deleted or added since. A neatly numbered album can easily play as 1, 3, 2, 10, 4…

**Long recordings.** The unit can't resume or seek well inside long tracks, which makes audiobooks, podcasts and radio recordings a chore. Cut into 10-minute parts, you can pick up close to where you left off and use the track buttons to jump through the recording.

## Features

**File sorter**

- Rewrites the directory tables of a FAT16/FAT32 drive so every folder plays in natural name order (`2 - …` before `10 - …`, like in Explorer).
- Works recursively on the whole drive, including its root folder.
- Shows the drive's contents in the order the M-918DAB sees them and marks every folder that's out of order, so you know whether it needs sorting at all.
- Reads the order back after sorting, so "Done" means it's really right.
- Leaves system folders alone and moves hidden files and OS clutter to the end.
- Only moves entries within the drive and never copies or rewrites file data, so it's quick even for large collections.
- **Stop** works at any time and leaves every file in its folder.
- Tells you right away if the M-918DAB can't read the drive (exFAT, NTFS).

**Audio splitter**

- Splits audio files into parts of a fixed length, e.g. 10 minutes. Drop in a single recording or a whole audiobook folder.
- Copies the audio instead of re-encoding it: fast and without any loss of quality.
- Numbers the parts (`01 - …`, `02 - …`) so they sort and play in the right order.
- Shows each file's tags and embedded cover art, and previews where the cuts will be.
- Installs FFmpeg for you if it's missing.

**Both**

- A Fluent design that follows Windows: light or dark mode, accent color and contrast themes.
- Shows the progress in the window and on its taskbar button.
- Remembers your folders and the part length.
- A single exe of about 360 KB.

## Requirements

- Windows 10 or 11 with .NET Framework 4.8, which is built into Windows 10 (version 1903 and later) and Windows 11.
- A USB stick formatted as **FAT32** (or FAT16). The M-918DAB can't read exFAT or NTFS.
- [FFmpeg](https://ffmpeg.org) (`ffmpeg.exe` and `ffprobe.exe`), for the audio splitter only. If it's missing, the app can install it.

## Installation

1. Download the latest build from the [Releases](../../releases/latest) page.
2. Put `M918DAB-Formatter.exe` in a folder of your choice and run the exe. There's no installer; all libraries are embedded in the exe.
3. The audio splitter needs FFmpeg. If it's missing, the splitter shows a notice, and **Install** downloads and installs it with [winget](https://learn.microsoft.com/windows/package-manager/winget/), the package manager of Windows. You can also run the command yourself:

   ```powershell
   winget install Gyan.FFmpeg
   ```

   Without winget, download a Windows build from [ffmpeg.org](https://ffmpeg.org/download.html#build-windows) and put `ffmpeg.exe` and `ffprobe.exe` in a folder on your `PATH` or next to `M918DAB-Formatter.exe`. If the app is already open, click **Check again**; there's no need to restart it.

## Usage

### Sorting a USB stick

1. Copy your music to the stick.
2. In the **File sorter**, click **Select folder** and select the stick, e.g. `E:\`, or drop it onto the window.
3. The tree shows the stick's current order, which is the order the M-918DAB will play it in. Folders that aren't in name order are marked. If all of them are fine, you're done.
4. Click **Sort**. When it's finished, the tree shows the new order and the line at the bottom says whether every folder is in order.
5. Eject the stick safely and plug it into the M-918DAB.

> [!WARNING]
> Sorting moves every file and folder below the selected folder. Back up anything you can't replace before the first run, and don't unplug the drive or let the PC sleep while a sort is running. To end a sort early, click **Stop** or close the window: everything in the folder being sorted is moved back into it first. If a sort was interrupted anyway, see [Troubleshooting](#a-sort-was-interrupted).

Entries are ordered like this:

- **Natural, case-insensitive name order**, the same as in Windows Explorer: `Track 2.mp3` comes before `Track 10.mp3`.
- **Folders and files are sorted together** by name. Folders don't come first.
- **Every subfolder** is sorted too.
- **Hidden and system entries** and OS clutter (`Thumbs.db`, `desktop.ini`, `.DS_Store`, `IndexerVolumeGuid`, `._*`) go to the end of their folder.
- **System folders** (`System Volume Information`, `$RECYCLE.BIN`, `RECYCLED`, `RECYCLER`, `FOUND.000`, `FOUND.001`, `LOST.DIR`, `.Trashes`, `.Spotlight-V100`, `.fseventsd`, `.TemporaryItems`) are skipped: they're neither moved nor sorted.

Good to know:

- **Pick the drive root** to sort everything. If you pick a subfolder, only its contents are sorted. The subfolder itself is recreated in the process and may end up at a different position among its neighbors.
- **Check again after every change** to the stick. New files take the first free slot Windows finds, which is often not where they belong. Click **Reload** or press `F5` to see whether the stick has to be sorted again.
- **Folder dates change.** Folders are recreated, so their creation dates are reset. Files keep their timestamps.

### Splitting a long recording

1. Switch to the **Audio splitter**. If a notice says that FFmpeg isn't installed, click **Install** and wait until the notice is gone. That can take a few minutes, and you can use the file sorter in the meantime.
2. Drop audio files or folders onto the list, or click **Add files** or **Add folder**. Folders are searched including their subfolders for MP3, WAV, FLAC, AAC, OGG and WMA files. For anything else FFmpeg can read, choose *All files* in the **Add files** dialog.
3. Set the part length with the slider (1–20 minutes) or type an exact value (1–100 minutes, e.g. `7.5`). It applies to every file in the list.
4. The list shows how many parts each file will give. Select a file to see where the cuts will be, along with its tags and cover art. Use the arrows below the cover to page through several of them.
5. Click **Split**. The Status column shows which files are done.

The parts are saved next to the originals, which stay untouched:

```text
Audiobook.mp3
01 - Audiobook.mp3
02 - Audiobook.mp3
03 - Audiobook.mp3
…
```

The numbers are zero-padded to at least two digits (`001` once there are 100 parts or more). Parts with the same names are replaced. The parts keep the source's format, so start from a format your M-918DAB can play. For the best result, split on your PC, copy the parts to the stick, then run the file sorter.

Files that aren't longer than a part are left alone, so adding a folder again doesn't split the parts in it once more. If you click **Stop**, finished files keep their parts, and the file in progress leaves nothing behind. **Split** then goes on with the files that aren't done yet. Once you change the part length, every file can be split again.

Right-click a file to show it in Explorer or remove it from the list, or press `Del`. Hover over it to see its full path and, if it failed, FFmpeg's reason.

The app remembers the last folder you sorted, the folder of the last audio file you added and the part length. They're stored per Windows user under `%LOCALAPPDATA%\M918DAB-Formatter\`.

## How it works

### Why the order gets scrambled

On FAT file systems, every folder is a table of 32-byte slots. A long file name takes one slot per 13 characters plus one; a short 8.3 name takes a single slot. Windows puts a new entry into the first run of free slots that's big enough, which is either the end of the table or a gap left by an entry that was deleted earlier. The M-918DAB, like many car stereos and hi-fis, simply plays the entries in table order.

### Reading the real order

`FatDirectory` opens a folder handle with `CreateFile` and lists its entries with `GetFileInformationByHandleEx(FileFullDirectoryInfo)`. On FAT volumes, the `FileIndex` Windows reports for an entry is its byte offset within the folder's table, so sorting by it gives the on-disk order. The folder tree uses this order on FAT, FAT32 and exFAT drives and falls back to the normal listing elsewhere.

On drives the M-918DAB can read, `DriveReader` reads every folder up front, and `SortFileHelper.IsInOrder` compares each one with the order a sort would give it. A folder that's marked is one that sorting would change. The same check runs again after every sort.

### Rewriting it

`SortFileHelper` works through the folders from the deepest level up. For each folder it:

1. Plans the target order with `NaturalFileNameComparer`, which uses `StrCmpLogicalW` (the comparison Explorer uses) and breaks ties with a case-insensitive ordinal comparison.
2. Creates a hidden staging folder in the parent folder, named `.reorder_stage_` plus the folder's name.
3. Moves every entry into the staging folder in the planned order. A new folder has no gaps, so the entries land in exactly that order.
4. Deletes the now empty original folder, renames the staging folder to the original name and gives it the original's attributes, so hidden folders stay hidden.

Because children are handled before their parent, the parent's own pass puts each child folder into its correct position afterwards. If a folder can't be completed, for example because a file is in use, its entries are moved back out of the staging folder and the error is shown. Since a staging folder's name says which folder it belongs to, a sort that finds one left over from an interrupted run moves its entries back before it starts.

### The drive root

The root folder can't be deleted or renamed, so its entries are moved into a staging folder inside the root, `.reorder_stage_`, and back again. At that point the root's table is full of gaps left by the entries that just moved out. Under the first-fit rule, a short 8.3 name moved back later could drop into a small gap in front of a long name moved back before it.

`FatDirectoryPacker` rules that out. Before anything moves back, it fills every free slot with empty single-slot filler files (`~PAK0000.TMP`, `~PAK0001.TMP`, …). It creates them in batches of eight and stops as soon as none of a batch lands in a gap. From then on, every entry that moves back can only be appended, so the planned order holds. The fillers are deleted afterwards, which leaves free slots in front of the sorted entries that players skip. Fillers left behind by an interrupted run are removed at the start of the next root sort.

### Splitting audio

If FFmpeg is missing, **Install** runs the `winget` command from [Installation](#installation) without a window. Once winget has finished, `FfmpegLocator` looks for `ffmpeg.exe` and `ffprobe.exe` again, and only finding both counts as a success. It reads the `PATH` from the registry, where winget has just added the new folder, so the app doesn't have to be restarted.

The app starts `ffprobe` and `ffmpeg` directly. `ffprobe` prints a file's duration and tags as JSON, and `ffmpeg` extracts the covers once a file is selected. The split uses FFmpeg's segment muxer with stream copy, roughly:

```text
ffmpeg -i "Audiobook.mp3" -map 0 -f segment -segment_time 600 -segment_start_number 1 -reset_timestamps 1 -c copy "~split-1a2b3c4d\%02d - Audiobook.mp3"
```

`-c copy` avoids re-encoding, `-map 0` keeps every stream (such as cover art), and `-reset_timestamps 1` lets each part start at 0:00. The parts go into a temporary folder next to the original and are moved out of it once all of them are complete.

Recordings are rarely cut to the exact second, so a 60-minute file often lasts a fraction of a second longer. That rest doesn't become a seventh 10-minute part: if less than a second would be left over, `SplitPlan` makes the parts a little longer instead.

## Building from source

You need Windows and **Visual Studio 2026** with the **.NET desktop development** workload. The code uses C# 14 features such as the `field` keyword, which older compilers reject.

1. Clone the repository and open `M918DAB-Formatter.slnx`.
2. Select the **Release** configuration and build. NuGet restores the packages automatically.
3. The app is written to `M918DAB-Formatter\bin\Release\net48\`.

To build from the command line, open a **Developer PowerShell for VS 2026** in the repository folder and run:

```powershell
msbuild M918DAB-Formatter.slnx -restore -p:Configuration=Release
```

With the .NET 10 SDK or later, `dotnet build -c Release` works too.

[Costura.Fody](https://github.com/Fody/Costura) embeds all NuGet dependencies into the exe at build time, so the output folder contains only `M918DAB-Formatter.exe`, its `.exe.config` and the `.pdb`.

The theme package contains the whole theme four times, but the app only needs one copy and the palettes for light, dark and high contrast. `TrimFluentTheme.targets` removes the rest before Costura embeds the library, which saves about 230 KB. If an update of the package renames one of the resources it keeps, the build fails and names it.

### Tech stack

| Area | Used |
| --- | --- |
| Language | C# 14 (`LangVersion` latest, nullable reference types) |
| Framework | .NET Framework 4.8, WPF |
| Theme | [PresentationFramework.Fluent](https://github.com/craq47/PresentationFramework.Fluent-NET48) 1.0.0, .NET's Fluent theme for WPF ported to .NET Framework 4.8 |
| Audio | [FFmpeg](https://ffmpeg.org), started as a separate program |
| Compiler support | [PolySharp](https://github.com/Sergio0694/PolySharp) 1.17.1, for C# features that need types .NET Framework lacks |
| Packaging | [Costura.Fody](https://github.com/Fody/Costura) 6.2.0 |
| Native APIs | `CreateFile`, `GetFileInformationByHandleEx` and job objects (kernel32), `StrCmpLogicalW` (shlwapi), title bar and window frame (user32, dwmapi), folder picker (`IFileOpenDialog`) |

## Troubleshooting

### "The M-918DAB only reads FAT16 and FAT32"

The drive has another file system, usually exFAT, so the M-918DAB can't play it at all and the sorter doesn't touch it. Back up the music, reformat the stick as FAT32, copy the music back and sort again. Windows' built-in formatter may only offer FAT32 for drives up to 32 GB.

### "The sort didn't finish" or "Not everything is in order"

Usually a file on the stick was open in another program, such as a media player, Explorer's preview pane or a virus scanner. Close it and sort again. A folder that couldn't be completed has its entries moved back where they were, but the playback order stays off until a sort finishes cleanly.

### A sort was interrupted

Stopping a sort or closing the app is safe: the entries of the folder in progress are moved back first. If the stick was pulled, the PC went to sleep or the app was killed mid-sort, though, some entries may be stuck in a staging folder named `.reorder_stage_` followed by the name of the folder they belong to (just `.reorder_stage_` for the drive root). The app recognizes these folders and says that an earlier sort was interrupted. The next sort that covers such a folder moves its entries back automatically before it changes anything else: sort the drive root again, or the affected folder or any folder above it.

Some staging folders can't be put back automatically: those left by older versions of the app, which end in a long ID instead of a folder name, and any holding an entry whose name is now taken by another file. A sort that finds one stops before changing anything and lists where they are. They're marked hidden and system, so in Explorer turn on *Hidden items* and, in the folder options, turn off *Hide protected operating system files*. Each one holds the contents of the folder that was being sorted when the run stopped: a folder in the same place, or the drive root. Move the items back where they belong (if their folder no longer exists, rename the staging folder to that name), delete the empty staging folder and sort again.

Empty `~PAK0000.TMP`-style files in the drive root are leftover fillers. The next sort of the drive root deletes them.

### The audio splitter says FFmpeg isn't installed

Click **Install**. If you've already installed FFmpeg yourself, click **Check again**. The app looks in its own folder and in the folders on your `PATH`, and it needs `ffprobe.exe` as well as `ffmpeg.exe`.

### "FFmpeg couldn't be installed"

The message shows what winget said last, for example that there's no internet connection. If it says that the package is installed already although the app can't find it, run `winget uninstall Gyan.FFmpeg` and click **Install** again. If winget isn't on your PC, install the *App Installer* from the Microsoft Store, or click **Download** and set up FFmpeg yourself as described under [Installation](#installation).

### A file fails to split

The Status column and the file's tooltip show FFmpeg's reason. A common one is a file whose name has the wrong extension, for example a FLAC file named `.mp3`: the parts get the same extension, and FFmpeg can't write FLAC audio into an MP3 file. Rename the file and add it again.

If the PC lost power or the app was killed during a split, a `~split-xxxxxxxx` folder can stay behind next to the recording. It's safe to delete.

## Limitations

- Windows only: the sorter depends on Win32 APIs and on how the Windows FAT driver places entries.
- Sorting supports FAT16 and FAT32 drives only.
- Tags are displayed, not edited.

## Credits

- [FFmpeg](https://ffmpeg.org) does all the audio work. It isn't bundled. The build that the app installs comes from [gyan.dev](https://www.gyan.dev/ffmpeg/builds/).
- [PresentationFramework.Fluent](https://github.com/craq47/PresentationFramework.Fluent-NET48) (MIT) by craq47 brings the Fluent theme of [WPF](https://github.com/dotnet/wpf) (MIT) to .NET Framework 4.8.
- [Costura.Fody](https://github.com/Fody/Costura) (MIT) packs all dependencies into the exe.
- [PolySharp](https://github.com/Sergio0694/PolySharp) (MIT) makes current C# features work on .NET Framework.

## License

Released under the [MIT License](LICENSE.txt).

This is an independent project. It isn't affiliated with or endorsed by Kenwood or JVCKENWOOD Corporation.
