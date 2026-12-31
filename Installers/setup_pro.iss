[Setup]
AppName=Rommau Studios - Kernel Pro (100%)
AppVersion=1.0.0
AppPublisher=Rommau Studios
DefaultDirName={autopf}\Rommau Studios\Kernel Pro
DefaultGroupName=Rommau Studios
OutputDir=C:\RommauStudios\RommauReal\Installers\Output
OutputBaseFilename=Instalador_Rommau_Pro_100_MultiLang
SetupIconFile=C:\RommauStudios\RommauReal\Assets\Assets\rommau_pro.ico
WizardImageFile=C:\RommauStudios\RommauReal\Assets\Assets\banner_pro.bmp
WizardSmallImageFile=C:\RommauStudios\RommauReal\Assets\Assets\small_pro.bmp
Compression=lzma2/ultra64
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\RommauPro.exe
ShowLanguageDialog=auto

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "portuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"

[CustomMessages]
spanish.LaunchApp=Ejecutar Rommau Kernel Pro ahora
english.LaunchApp=Launch Rommau Kernel Pro now
portuguese.LaunchApp=Executar o Rommau Kernel Pro agora
french.LaunchApp=Lancer Rommau Kernel Pro maintenant
german.LaunchApp=Rommau Kernel Pro jetzt starten
italian.LaunchApp=Avvia Rommau Kernel Pro ora

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "C:\RommauStudios\RommauReal\Dist\Rommau_Kernel_Pro_100\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Rommau Kernel Pro (100%)"; Filename: "{app}\RommauPro.exe"
Name: "{autodesktop}\Rommau Kernel Pro (100%)"; Filename: "{app}\RommauPro.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\RommauPro.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent
