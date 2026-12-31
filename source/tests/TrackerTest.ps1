$ErrorActionPreference='Stop'
$source=Split-Path $PSScriptRoot
$game=Join-Path (Split-Path $source) 'Runtime/Game'
$managed=Join-Path $game 'Spellcaster University_Data/Managed'
$bin=Join-Path $source 'build/Tracker'
New-Item -ItemType Directory -Path $bin -Force | Out-Null
Copy-Item "$source/build/UniversityAP.dll","$source/build/Newtonsoft.Json.dll","$source/build/Archipelago.MultiClient.Net.dll","$game/BepInEx/core/*.dll","$managed/Assembly-CSharp*.dll","$managed/UnityEngine*.dll" $bin -Force
$files=(Get-ChildItem "$game/UniversityAP/Saves" -Filter save.xml -Recurse).FullName
if(!$files){throw 'Tracker tests require a saved AP university.'}
$compiler="$env:windir/Microsoft.NET/Framework64/v4.0.30319/csc.exe"
Push-Location $bin
try {
 & $compiler /nologo /r:UniversityAP.dll /r:Newtonsoft.Json.dll /r:BepInEx.dll /r:UnityEngine.dll /r:UnityEngine.CoreModule.dll "$PSScriptRoot\TrackerTest.cs"
 if($LASTEXITCODE){throw 'Tracker test compile failed'}
 & ./TrackerTest.exe $files
 if($LASTEXITCODE){throw 'Tracker test failed'}
} finally {Pop-Location}
