[Setup]
AppName=Rommau Studios - Kernel Free (30%)
AppVersion=1.0.0
AppPublisher=Rommau Studios
DefaultDirName={autopf}\Rommau Studios\Kernel Free
DefaultGroupName=Rommau Studios
OutputDir=C:\RommauStudios\RommauReal\Installers\Output
OutputBaseFilename=Instalador_Rommau_Free_30_MultiLang
SetupIconFile=C:\RommauStudios\RommauReal\Assets\Assets\rommau_free.ico
WizardImageFile=C:\RommauStudios\RommauReal\Assets\Assets\banner_free.bmp
WizardSmallImageFile=C:\RommauStudios\RommauReal\Assets\Assets\small_free.bmp
Compression=lzma2/ultra64
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\RommauFree.exe
ShowLanguageDialog=auto

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "portuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"

[CustomMessages]
spanish.LaunchApp=Ejecutar Rommau Kernel Free ahora
english.LaunchApp=Launch Rommau Kernel Free now
portuguese.LaunchApp=Executar o Rommau Kernel Free agora
french.LaunchApp=Lancer Rommau Kernel Free maintenant
german.LaunchApp=Rommau Kernel Free jetzt starten
italian.LaunchApp=Avvia Rommau Kernel Free ora

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "C:\RommauStudios\RommauReal\Dist\Rommau_Kernel_Free_30\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Rommau Kernel Free (30%)"; Filename: "{app}\RommauFree.exe"
Name: "{autodesktop}\Rommau Kernel Free (30%)"; Filename: "{app}\RommauFree.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\RommauFree.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent
