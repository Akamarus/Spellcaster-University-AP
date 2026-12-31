param([switch]$ClientOnly,[switch]$WorldOnly,[switch]$Setup,[string]$GamePath)
$ErrorActionPreference="Stop"
$s=$PSScriptRoot
$d=Join-Path (Split-Path $s) 'Runtime/Game'
if($GamePath){$d=$GamePath}
$m=Join-Path $d 'Spellcaster University_Data/Managed'
$p=Join-Path $d 'BepInEx/plugins/UniversityAP'
$v=Join-Path $s build
New-Item -ItemType Directory -Path $v -Force | Out-Null
if(!$ClientOnly -and !$Setup){
Add-Type -AssemblyName System.IO.Compression;Add-Type -AssemblyName System.IO.Compression.FileSystem
$file="$v/spellcaster_university.apworld"
$archive=New-Object IO.Compression.ZipArchive([IO.File]::Create($file),[IO.Compression.ZipArchiveMode]::Create)
try{
 foreach($part in @('archipelago.json','__init__.py','catalog.py','checks.py','milestones.py','items.py','options.py','career_requirements.py','tracker_rules.py')){
  [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,"$s/spellcaster_university/$part","spellcaster_university/$part") | Out-Null
 }
}finally{$archive.Dispose()}
}
if($WorldOnly){return}
$compiler="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $compiler /nologo /target:winexe /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "/out:$(Split-Path $s)\SpellcasterAP.exe" "$s\Prepare.cs" "$s\Launcher.cs"
if($LASTEXITCODE){throw "launcher build"}

if($Setup){
 & (Join-Path (Split-Path $s) 'SpellcasterAP.exe') setup | Out-Host
 if($LASTEXITCODE){throw "runtime setup"}
 return
}
# The APWorld and client share one ordered location catalog.
$labels=(Get-Content "$s/spellcaster_university/checks.py" -Raw -Encoding UTF8) -replace '(?s)^.*?CHECKS = ',''
$names=ConvertFrom-Json $labels
if($names.Count -ne 600 -or ($names|Sort-Object -Unique).Count -ne 600){throw 'Invalid location catalog'}
$body=($names | ForEach-Object {ConvertTo-Json -InputObject $_ -Compress}) -join ",`n"
$items=ConvertFrom-Json ((Get-Content "$s/spellcaster_university/items.py" -Raw -Encoding UTF8) -replace '(?s)^.*?ITEMS = ','')
if($items.Count -ne 136 -or ($items | Where-Object {$_} | Sort-Object -Unique).Count -ne 129){throw 'Invalid item catalog'}
$itemBody=($items | ForEach-Object {ConvertTo-Json -InputObject $_ -Compress}) -join ", "
Set-Content "$v/CheckNames.cs" "namespace UniversityAP { public sealed partial class University { static readonly string[] CheckNames = {$body}; internal static readonly string[] ItemNames = {$itemBody}; } }" -Encoding UTF8
$csc=(Get-ChildItem 'C:\Program Files\dotnet\sdk\*\Roslyn\bincore\csc.dll'|Select-Object -Last 1).FullName
$refs=@("$d\BepInEx\core\0Harmony.dll","$d\BepInEx\core\BepInEx.dll","$p\Archipelago.MultiClient.Net.dll","$p\Newtonsoft.Json.dll")+@('mscorlib','System','System.Core','netstandard','Assembly-CSharp','Assembly-CSharp-firstpass','UnityEngine','UnityEngine.CoreModule','UnityEngine.IMGUIModule','UnityEngine.UI','Unity.TextMeshPro','UnityEngine.UIModule','UnityEngine.InputLegacyModule','UnityEngine.TextRenderingModule','System.Xml').ForEach({"$m\$_.dll"})
dotnet $csc /nologo /nostdlib /target:library "/out:$v\UniversityAP.dll" ($refs|ForEach-Object {"/r:$_"}) "$v\CheckNames.cs" "$s\University.cs" "$s\ServerAddress.cs" "$s\Progress.cs" "$s\Tracker.cs" "$s\TextClient.cs" "$s\QuickPlay.cs" "$s\Release.cs" "$s\Milestones.cs" "$s\Session.cs" "$s\Balance.cs" "$s\AutoCareers.cs"
if($LASTEXITCODE){throw "compile"}
Copy-Item "$p/Archipelago.MultiClient.Net.dll","$p/Newtonsoft.Json.dll" $v -Force
foreach($type in @('ReleaseRules','SpecialistRules')){
dotnet $csc /nologo /nostdlib "/out:$v\$type.exe" ($refs|ForEach-Object {"/r:$_"}) "$s\Progress.cs" "$s\Release.cs" "$s\Milestones.cs" "$s\tests\$type.cs"
if($LASTEXITCODE){throw "tests compile"}
}

$mod=Join-Path (Split-Path $s) 'mod'
New-Item -ItemType Directory -Force $mod | Out-Null
Copy-Item "$v/UniversityAP.dll" $mod -Force
