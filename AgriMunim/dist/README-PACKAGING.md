# AgriMunim 1.0.0 - packaging notes

## What this build is

`dist/AgriMunim/` is the Release build of the desktop app, published framework-dependent
(64-bit Windows on .NET 8). It is not signed, so Windows SmartScreen may ask for
"More info > Run anyway" the first time.

## Requirement

The PC needs the **.NET 8 Desktop Runtime (x64)**:
https://dotnet.microsoft.com/download/dotnet/8.0/runtime

Already-present runtimes can be checked with:

    dotnet --list-runtimes

Look for `Microsoft.WindowsDesktop.App 8.x`.

## Run it

Run `AgriMunim.exe` from the `AgriMunim` folder. Keep the whole folder together -
the exe needs the DLLs beside it. Do not run it from inside the ZIP.

## Where the shop's data lives

    %LOCALAPPDATA%\AgriMunim\agrimunim.db     database
    %LOCALAPPDATA%\AgriMunim\logs\*.log       one log file per day

Nothing the app writes lives in the program folder, so:

- upgrading is "close the app, replace the folder, start it again";
- uninstalling or moving the program never touches invoices, stock or udhaar.

Back up from inside the app (Backup screen); the backup file is encrypted and can
be stored on a pen drive or in cloud storage.

## Rebuilding this package

    cd AgriMunim
    sh tools/dotnet.sh build AgriMunim.sln -c Release
    sh tools/dotnet.sh publish src/AgriMunim.Desktop/AgriMunim.Desktop.csproj -c Release -o dist/AgriMunim --no-self-contained

Then re-zip `dist/AgriMunim` as `dist/AgriMunim-1.0.0-win64.zip`.

The icon is generated from code, not hand-drawn:

    python tools/make-icon.py

## Installer

`packaging/AgriMunim.iss` is an Inno Setup 6 script that wraps the published folder
(`%ProgramFiles%\AgriMunim`, Start-menu and desktop shortcuts, uninstall that leaves
`%LOCALAPPDATA%\AgriMunim` alone). Compile it on a machine with Inno Setup installed:

    iscc packaging/AgriMunim.iss

It has not been compiled yet, so treat the installer as unverified until that first
compile plus an install/uninstall cycle on a clean PC.

## Known gap before shipping

A self-contained build (`-r win-x64 --self-contained`) would remove the .NET runtime
prerequisite but needs the runtime packs downloaded from nuget.org, which the build
machine cannot reach yet.
