$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    ./source/Build.ps1
    ./source/build/ReleaseRules.exe
    if ($LASTEXITCODE) { throw 'Rule tests failed' }
    $out = 'source/build/Release'
    New-Item -ItemType Directory -Force $out | Out-Null
    Copy-Item source/build/spellcaster_university.apworld,SpellcasterUniversity.yaml $out -Force
    $zip = [IO.Compression.ZipArchive]::new([IO.File]::Create((Join-Path (Resolve-Path $out) 'Spellcaster-University-AP-Windows.zip')), 'Create')
    try {
        foreach ($path in 'Play.cmd','Prepare.exe','mod/UniversityAP.dll','START HERE.txt','SpellcasterUniversity.yaml','source/build/spellcaster_university.apworld') {
            $name = $path.Replace('source/build/','')
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,(Resolve-Path $path).Path,$name) | Out-Null
        }
    } finally { $zip.Dispose() }
} finally { Pop-Location }
