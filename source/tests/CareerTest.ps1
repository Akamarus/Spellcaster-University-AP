$ErrorActionPreference='Stop'
$bin=Join-Path (Split-Path $PSScriptRoot) 'build/Tracker'
$compiler="$env:windir/Microsoft.NET/Framework64/v4.0.30319/csc.exe"
Push-Location $bin
try {
 & $compiler /nologo "/r:$env:windir/Microsoft.NET/Framework64/v4.0.30319/netstandard.dll" /r:UniversityAP.dll /r:Assembly-CSharp.dll /r:0Harmony.dll /r:BepInEx.dll /r:UnityEngine.dll /r:UnityEngine.CoreModule.dll "$PSScriptRoot\CareerTest.cs"
 if($LASTEXITCODE){throw 'Career test compile failed'}
 & ./CareerTest.exe
 if($LASTEXITCODE){throw 'Career test failed'}
} finally {Pop-Location}


