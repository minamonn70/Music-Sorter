# MusicSorter

MusicSorter is a Windows console application that reads MP3 ID3v1 metadata and sorts a folder of music by file name, file size, track title, artist, or album. It can display the sorted results and copy all or a selected range into a named subfolder.

## Features

- Sort MP3 files by name, size, title, artist, or album
- View file name, size, title, artist, and album
- Copy every sorted file or a selected range
- Create named output folders under `Sorted Music`
- Add sorting order values to MP3 comment metadata

## Requirements

- Windows
- .NET Framework 4.5 or later
- Visual Studio 2012 or a newer version with MSBuild and .NET desktop build tools

## Open and build

1. Open `MusicSorter.sln` in Visual Studio.
2. Set `MusicSorter` as the startup project.
3. Select **Build > Build Solution**.

To build from Command Prompt or Developer PowerShell:

```powershell
msbuild MusicSorter.sln /t:Build /p:Configuration=Debug
```

## Run

From Visual Studio, start the project with **F5** or **Ctrl+F5**.

From PowerShell, run:

```powershell
.\MusicSorter\bin\Debug\MusicSorter.exe "C:\path\to\your\music"
```

If no folder is supplied, the application looks for a `Music` folder next to the executable. If that folder is missing, it prompts for a folder path.

Only files with the `.mp3` extension in the top level of the selected folder are loaded. The application looks for ID3v1 metadata in the final 128 bytes of each MP3 file.

## Using the application

1. Enter `1` through `5` to choose Name, Size, Title, Artist, or Album sorting.
2. After the sorted list appears, choose:
   - `1` to copy a range of files
   - `2` to return and choose another sort
   - `3` to copy all files
3. When copying, enter a folder name. Files are created under:

```text
<selected music folder>\Sorted Music\<folder name>\
```

## Project structure

```text
MusicSorter.sln          Solution file
MusicSorter/
  MusicSorter.csproj     .NET Framework project
  Program.cs             Console entry point and menu
  MusicSorter.cs         Sorting and copying behavior
  Mp3Reader.cs           Reads and updates MP3 metadata
  Mp3Tag.cs              MP3 metadata model
  Properties/
    AssemblyInfo.cs       Assembly metadata
```
