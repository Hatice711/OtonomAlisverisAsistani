; Otonom Alışveriş Asistanı - Inno Setup kurulum betiği
; Derlemeden önce Visual Studio'da çözüm "Release" modunda derlenmelidir.

#define UygulamaAdi "Otonom Alışveriş Asistanı"
#define UygulamaSurumu "1.0"
#define Gelistirici "Hatice Kırmızıgül"
#define ExeAdi "AlisverisAsistani.UI.exe"
#define CiktiKlasoru "..\AlisverisAsistani.UI\bin\Release\net10.0-windows"

[Setup]
AppId={{6B1E2C3A-7F4D-4E2B-9A61-0C5D8E3F2A71}
AppName={#UygulamaAdi}
AppVersion={#UygulamaSurumu}
AppPublisher={#Gelistirici}
DefaultDirName={autopf}\OtonomAlisverisAsistani
DefaultGroupName={#UygulamaAdi}
UninstallDisplayIcon={app}\{#ExeAdi}
OutputDir=Cikti
OutputBaseFilename=OtonomAlisverisAsistani_Setup
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
InfoBeforeFile=KurulumOncesi.txt

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol oluştur"; GroupDescription: "Ek simgeler:"

[Files]
Source: "{#CiktiKlasoru}\*"; DestDir: "{app}"; Excludes: "appsettings.json,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\AlisverisAsistani.UI\appsettings.example.json"; DestDir: "{app}"; DestName: "appsettings.json"; Flags: onlyifdoesntexist

[Icons]
Name: "{group}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"
Name: "{group}\{#UygulamaAdi} Kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; Tasks: masaustu

[Run]
Filename: "{app}\{#ExeAdi}"; Description: "{#UygulamaAdi} uygulamasını şimdi başlat"; Flags: nowait postinstall skipifsilent
