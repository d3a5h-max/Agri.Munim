# AgriMunim 1.0.0 - install sheet for the shop PC

Print this page and carry it with the pen drive.

## What to carry

| # | Item | Size | Where to get it |
|---|------|------|-----------------|
| 1 | `AgriMunim-1.0.0-win64.zip` | 12.6 MB | `AgriMunim/dist/` |
| 2 | `windowsdesktop-runtime-8.0.x-win-x64.exe` | ~58 MB | https://dotnet.microsoft.com/download/dotnet/8.0/runtime - "Windows Desktop Runtime 8.0.x, x64" |

The build machine has no internet, so download item 2 on any connected PC before leaving.

## On the shop PC

1. **Install the runtime first.** Double-click the `windowsdesktop-runtime` file, click Install, wait for Finish.
2. **Copy and extract the ZIP.** Right-click the ZIP, Extract All, choose
   `C:\Program Files\AgriMunim` (asks for admin) or
   `C:\Users\<owner>\AppData\Local\Programs\AgriMunim` (no admin needed).
3. **Check the folder.** `AgriMunim.exe` must sit next to 32 other files. Never run the exe from
   inside the ZIP window - extract it first.
4. **Start the app.** Double-click `AgriMunim.exe`.
   If Windows says "Windows protected your PC", click **More info** then **Run anyway**.
5. **Fill the setup wizard** (shows once):
   - shop name, owner name, mobile number
   - village / town, PIN code, shop address
   - GSTIN (optional, format is checked only)
   - state, financial year
   - invoice number prefix (e.g. `INV`), invoice paper size
   - application language and invoice language
   - owner PIN (optional, 4 to 6 digits)
6. **Make the shortcut.** Right-click `AgriMunim.exe`, Send to, Desktop (create shortcut).
   Pin it to Start so the owner finds it.
7. **Set the printer.** In Windows Settings, set the shop printer as default. Invoice and
   voucher printing use the Windows print dialog.
8. **Take the first backup.** Open the app's Backup screen and save the backup file on the
   pen drive. Repeat every day - that encrypted file is the only safety net.

## Tell the owner

- All shop data is in `%LOCALAPPDATA%\AgriMunim\agrimunim.db`, one set per Windows user.
  If the PC has two Windows logins, each one has separate shop data.
- Replacing the app folder with a newer version never deletes data.
- No internet is needed for billing, stock, udhaar, reports or printing.

## If something goes wrong

| Symptom | Fix |
|---------|-----|
| "AgriMunim could not open its local database" | Close the app, check the folder is not read-only, start again. Nothing was changed. |
| Exe does nothing or says a runtime is missing | Install item 2 above, then start the app again. |
| Antivirus blocks the exe | Add the install folder to the antivirus exclusions. |
| App behaves oddly on first launch | The exe was run from inside the ZIP; extract it and run from the extracted folder. |
| Need to see what happened | Log files: `%LOCALAPPDATA%\AgriMunim\logs\agrimunim-YYYY-MM-DD.log` |

## Moving data from a test PC to the shop PC

Backup on the test PC (Backup screen), copy the backup file across, then Restore it on the
shop PC instead of filling the setup wizard.

## A single setup.exe instead

`AgriMunim/packaging/AgriMunim.iss` installs the app to `%ProgramFiles%\AgriMunim`, adds
Start-menu and desktop shortcuts, checks for the .NET 8 Desktop Runtime and leaves the data
folder untouched on uninstall. It must be compiled once on a machine that has Inno Setup:
`iscc packaging/AgriMunim.iss`. Not compiled or tested yet.
