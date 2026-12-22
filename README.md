# Ibrahim Baig Office

A Windows desktop suite for writing documents, working with spreadsheets and creating presentations. Set separate font defaults for each editor, check documents for missing fonts, and start new files in Urdu with right-to-left layouts. [ONLYOFFICE Desktop Editors](https://github.com/ONLYOFFICE/DesktopEditors) provides the editing tools.

**[Download for Windows x64](https://github.com/ibrahimbaig334/ibrahimbaig-office/releases/latest/download/Ibrahim-Baig-Office-Setup-x64.exe)** · [Release notes and checksums](https://github.com/ibrahimbaig334/ibrahimbaig-office/releases/latest) · [Report an issue](https://github.com/ibrahimbaig334/ibrahimbaig-office/issues)

![Ibrahim Baig Office home screen with blank files, editable templates and recent files](docs/home.png)

## Install on Windows

You need Windows 10 (1809 or later) or Windows 11 x64, .NET Framework 4.8 or later, and about 2 GB of free space during setup.

1. Download **Ibrahim-Baig-Office-Setup-x64.exe** from [Releases](https://github.com/ibrahimbaig334/ibrahimbaig-office/releases).
2. Run the installer. It downloads the [official ONLYOFFICE 10.0.0 Windows archive](https://github.com/ONLYOFFICE/DesktopEditors/releases/tag/v10.0.0) (about 397 MB) and checks its SHA-256 before extraction.
3. Open **Ibrahim Baig Office** from Start or the optional desktop shortcut. You can now edit local files offline without an account.

Setup installs for your Windows account in `%LOCALAPPDATA%\Programs\Ibrahim Baig Office` and leaves existing file associations alone. You can delete the installer and any source checkout after installation. Save your own documents outside the installation and source folders.

**Updates and removal.** Close the editors and run a newer installer to update. To uninstall, open **Settings → Apps**, find **Ibrahim Baig Office** and choose **Uninstall**.

<details>
<summary>Verify the download or install offline</summary>

The installer is unsigned. Windows may show an unknown-publisher warning. You can compare the installer hash with the `.sha256` file on the same release. In PowerShell, run this in the download folder.

```powershell
Get-FileHash .\Ibrahim-Baig-Office-Setup-x64.exe -Algorithm SHA256
```

For offline setup, download [DesktopEditors_x64.zip](https://github.com/ONLYOFFICE/DesktopEditors/releases/download/v10.0.0/DesktopEditors_x64.zip) on a connected PC. Put the unopened archive beside the installer with that exact filename. Setup uses the local archive and applies the same checksum check.

</details>

## Choose an app

| Start menu entry | New file | Home shortcut | Included templates |
| --- | --- | --- | --- |
| Ibrahim Baig Write | DOCX document | Ctrl+1 | Project brief, Meeting notes |
| Ibrahim Baig Sheets | XLSX workbook | Ctrl+2 | Monthly budget, Project tracker |
| Ibrahim Baig Slides | PPTX presentation | Ctrl+3 | Project pitch, Quarterly review |

- Drag files onto Home or press **Ctrl+O** to browse. Use **Ctrl+F** to search and pin frequently used files.
- Open the three-dot menu beside a recent file for read-only access to DOCX, XLSX or PPTX. For DOCX, you can also open with Track Changes enabled.
- Choose a template to save an editable copy. The budget workbook includes formulas, and the project tracker includes filters and status lists.
- Use **Check file fonts** to compare named fonts in a file against the fonts available to the suite. The check includes styles and theme defaults, which may reference unused fonts. It skips embedded fonts and language-specific theme mappings.

## Write in Urdu

Open **Font defaults**, select the app, then choose **Use Urdu**. Type in the preview to check the script and size. **Save and create** starts a right-to-left file. **Save defaults** applies the style to future blank files made through the launcher. Existing documents and templates keep their formatting.

The launcher prefers Microsoft's [Urdu Typesetting](https://learn.microsoft.com/en-us/typography/font-list/urdu-typesetting) when installed. It also includes Noto Nastaliq Urdu Regular and Bold. Microsoft provides Urdu Typesetting through [Arabic Script Supplemental Fonts](https://learn.microsoft.com/en-us/windows/deployment/windows-missing-fonts). To type Urdu, choose your Urdu keyboard in Windows.

<details>
<summary>Preview the Urdu font settings</summary>

![Right-to-left Urdu preview and font controls for a new document](docs/urdu.png)

</details>

## Compatibility and local data

The editing windows retain the ONLYOFFICE interface. Microsoft Office files can render or calculate differently, especially with VBA, Power Query, add-ins, advanced animations and uncommon fonts. Test a copy of important files before replacing the originals.

The launcher stores settings, recent paths and pins in `%LOCALAPPDATA%\IbrahimBaigOffice`. The editors use `%LOCALAPPDATA%\ONLYOFFICE\DesktopEditors`. Home reads the editor's local recent-file list. Removing a recent entry from Home leaves the file on disk. Uninstalling preserves these user profiles.

## Build from source

Use Windows x64 with Windows PowerShell 5.1, the .NET Framework 4.8 compiler, Git, `curl.exe` and `tar.exe`. The first build downloads and verifies the editor archive. Run these commands from a writable directory.

```powershell
git clone https://github.com/ibrahimbaig334/ibrahimbaig-office.git
Set-Location ibrahimbaig-office
.\build.ps1 -Test -Installer
& '.\Suite\Ibrahim Baig Office.exe'
```

| Command | Result |
| --- | --- |
| `.\build.ps1` | Compiles the WPF launcher and three app shortcuts into `Suite\`. |
| `.\build.ps1 -Test` | Checks package generation, font references, right-to-left layouts, settings and navigation. Writes temporary files under `.build\tests\`. |
| `.\build.ps1 -Installer` | Builds the setup executable and SHA-256 file in `dist\` using a verified portable copy of [Inno Setup](https://github.com/jrsoftware/issrc). |
| `.\build.ps1 -GenerateTemplates` | Regenerates the six templates with Node.js and npm. This is optional. |

The [release workflow](.github/workflows/release.yml) builds and tests a matching version tag, verifies installation and removal on a clean Windows runner, and publishes the installer and checksum.

## Credits and licenses

- [ONLYOFFICE Desktop Editors](https://github.com/ONLYOFFICE/DesktopEditors/tree/v10.0.0) by Ascensio System SIA is downloaded from the upstream release during setup. See its [AGPLv3 license and additional terms](Suite/ONLYOFFICE-LICENSE.txt).
- [Noto Nastaliq Urdu](https://github.com/notofonts/nastaliq/releases/tag/NotoNastaliqUrdu-v4.000) is included under the [SIL Open Font License](src/fonts/OFL.txt). Microsoft font files are excluded.
- The launcher, templates and installer are an independent project. Third-party licenses apply to their respective components.
