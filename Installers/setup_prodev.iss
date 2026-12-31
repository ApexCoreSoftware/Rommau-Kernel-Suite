[Setup]
AppName=Rommau Studios - Kernel Pro Developer (100%)
AppVersion=1.0.0
AppPublisher=Rommau Studios
DefaultDirName={autopf}\Rommau Studios\Kernel Pro Developer
DefaultGroupName=Rommau Studios
OutputDir=C:\RommauStudios\RommauReal\Installers\Output
OutputBaseFilename=Instalador_Rommau_ProDev_100_MultiLang
SetupIconFile=C:\RommauStudios\RommauReal\Assets\Assets\rommau_prodev.ico
WizardImageFile=C:\RommauStudios\RommauReal\Assets\Assets\banner_prodev.bmp
WizardSmallImageFile=C:\RommauStudios\RommauReal\Assets\Assets\small_prodev.bmp
Compression=lzma2/ultra64
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\RommauProDev.exe
ShowLanguageDialog=auto

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "portuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"

[CustomMessages]
spanish.LaunchApp=Ejecutar Rommau Kernel Pro Developer ahora
english.LaunchApp=Launch Rommau Kernel Pro Developer now
portuguese.LaunchApp=Executar o Rommau Kernel Pro Developer agora
french.LaunchApp=Lancer Rommau Kernel Pro Developer maintenant
german.LaunchApp=Rommau Kernel Pro Developer jetzt starten
italian.LaunchApp=Avvia Rommau Kernel Pro Developer ora

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "C:\RommauStudios\RommauReal\Dist\Rommau_Kernel_ProDev_100\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Rommau Kernel Pro Developer (100%)"; Filename: "{app}\RommauProDev.exe"
Name: "{autodesktop}\Rommau Kernel Pro Developer (100%)"; Filename: "{app}\RommauProDev.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\RommauProDev.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent
