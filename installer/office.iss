#define Product "Ibrahim Baig Office"
#define Repo "https://github.com/ibrahimbaig334/ibrahimbaig-office"
#define Version GetVersionNumbersString("..\Suite\Ibrahim Baig Office.exe")
#define EngineZip "DesktopEditors_x64.zip"

[Setup]
AppId={{AC42AA1F-188C-426B-A484-3A7DB37DB543}
AppName={#Product}
AppVersion={#Version}
AppPublisher=Ibrahim Baig
AppPublisherURL={#Repo}
AppSupportURL={#Repo}/issues
AppUpdatesURL={#Repo}/releases
VersionInfoVersion={#Version}
DefaultDirName={localappdata}\Programs\{#Product}
DefaultGroupName={#Product}
DisableProgramGroupPage=yes
DisableDirPage=yes
DisableWelcomePage=no
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
MinVersion=10.0.17763
SetupIconFile=..\.build\Icon0.ico
UninstallDisplayIcon={app}\{#Product}.exe
UninstallDisplayName={#Product}
OutputDir=..\dist
OutputBaseFilename=Ibrahim-Baig-Office-Setup-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchiveExtraction=auto
CloseApplications=no
RestartApplications=no

[Messages]
WelcomeLabel2=Install [name] for your Windows account.%n%nSetup downloads ONLYOFFICE Desktop Editors from its official GitHub release (about 397 MB) and verifies the archive before extraction. Allow 2 GB of free disk space.%n%nClose any open copies of Ibrahim Baig Office and ONLYOFFICE Desktop Editors before continuing.

[Tasks]
Name: desktopicon; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; Both paths use the same pinned upstream archive. Inno tracks each extracted file for uninstall.
Source: "{src}\{#EngineZip}"; DestDir: "{app}\Engine"; Hash: "{#EngineHash}"; ExternalSize: 1070010975; Flags: external extractarchive recursesubdirs ignoreversion; Check: HasLocalArchive
Source: "{#EngineUrl}"; DestName: "{#EngineZip}"; DestDir: "{app}\Engine"; Hash: "{#EngineHash}"; ExternalSize: 1070010975; Flags: external download extractarchive recursesubdirs ignoreversion; Check: not HasLocalArchive
Source: "..\Suite\{#Product}.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Suite\Write.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Suite\Sheets.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Suite\Slides.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Suite\Templates\*"; DestDir: "{app}\Templates"; Flags: ignoreversion
Source: "..\Suite\{#Product} Light.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Suite\ONLYOFFICE-LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\src\fonts\*"; DestDir: "{app}\Engine\fonts\Nastaliq"; Flags: ignoreversion

[Icons]
Name: "{group}\{#Product}"; Filename: "{app}\{#Product}.exe"; WorkingDir: "{app}"
Name: "{group}\Ibrahim Baig Write"; Filename: "{app}\Write.exe"; WorkingDir: "{app}"
Name: "{group}\Ibrahim Baig Sheets"; Filename: "{app}\Sheets.exe"; WorkingDir: "{app}"
Name: "{group}\Ibrahim Baig Slides"; Filename: "{app}\Slides.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\{#Product}"; Filename: "{app}\{#Product}.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#Product}.exe"; Description: "{cm:LaunchProgram,{#Product}}"; Flags: nowait postinstall skipifsilent

[Code]
function HasLocalArchive: Boolean;
begin
  Result := FileExists(ExpandConstant('{src}\{#EngineZip}'));
end;

function InitializeSetup: Boolean;
begin
  Result := IsDotNetInstalled(net48, 0);
  if not Result then
    SuppressibleMsgBox('Install Microsoft .NET Framework 4.8 or later, then run Setup again.', mbError, MB_OK, IDOK);
end;
