[Setup]
AppId=SimpleCalculator-CP390
AppName=SimpleCalculator
AppVersion=1.2.0
DefaultDirName={localappdata}\Programs\SimpleCalculator
DefaultGroupName=SimpleCalculator
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
OutputDir=artifacts
OutputBaseFilename=SimpleCalculator-1.2.0-setup

[Files]
Source: "publish\final\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion

[Icons]
Name: "{group}\SimpleCalculator"; Filename: "{app}\SimpleCalculator.exe"
