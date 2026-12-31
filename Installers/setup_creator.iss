[Setup]
AppName=Rommau Studios - Architect Studio (Creator)
AppVersion=1.0.0
AppPublisher=Rommau Studios
DefaultDirName={autopf}\Rommau Studios\Architect Studio
DefaultGroupName=Rommau Studios
OutputDir=C:\RommauStudios\RommauReal\Installers\Output
OutputBaseFilename=Instalador_Rommau_Architect_Studio_MultiLang
SetupIconFile=C:\RommauStudios\RommauReal\Assets\Assets\rommau_creator.ico
WizardImageFile=C:\RommauStudios\RommauReal\Assets\Assets\banner_creator.bmp
WizardSmallImageFile=C:\RommauStudios\RommauReal\Assets\Assets\small_creator.bmp
Compression=lzma2/ultra64
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\RommauCreator.exe
ShowLanguageDialog=auto

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "portuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"

[CustomMessages]
spanish.LaunchApp=Ejecutar Rommau Architect Studio ahora
english.LaunchApp=Launch Rommau Architect Studio now
portuguese.LaunchApp=Executar o Rommau Architect Studio agora
french.LaunchApp=Lancer Rommau Architect Studio maintenant
german.LaunchApp=Rommau Architect Studio jetzt starten
italian.LaunchApp=Avvia Rommau Architect Studio ora

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "C:\RommauStudios\RommauReal\Dist\Rommau_Architect_Studio\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Rommau Architect Studio (Creator)"; Filename: "{app}\RommauCreator.exe"
Name: "{autodesktop}\Rommau Architect Studio (Creator)"; Filename: "{app}\RommauCreator.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\RommauCreator.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent
