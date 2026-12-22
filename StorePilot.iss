
#define MyAppName "StorePilot"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "StorePilot"

[Setup]
AppId={{A7D9C1E4-6B32-4F85-9A21-3E7C8D5B1042}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}

DefaultDirName={autopf}\StorePilot
DefaultGroupName={#MyAppName}

OutputDir=artifacts\installer
OutputBaseFilename=StorePilot-Setup-v{#MyAppVersion}

ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64

PrivilegesRequired=admin
WizardStyle=modern

Uninstallable=yes
UninstallDisplayName={#MyAppName}

DisableProgramGroupPage=yes
SetupLogging=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: checkedonce

[Files]
Source: "artifacts\pilot-release\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\StorePilot"; Filename: "{app}\Start-StorePilot.bat"; WorkingDir: "{app}"
Name: "{autodesktop}\StorePilot"; Filename: "{app}\Start-StorePilot.bat"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\Start-StorePilot.bat"; Description: "Launch StorePilot"; Flags: postinstall nowait skipifsilent
