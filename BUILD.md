# Building from source

For a normal install, follow [Getting started](INSTALL.md).

Use PowerShell 7 on Windows x64. To build just the APWorld, run `./source/Build.ps1 -WorldOnly`. The output is in source/build.

For the client, install the Steam game, .NET Framework 4.8 and a .NET SDK in its default location. In the project folder run

~~~powershell
./source/Build.ps1 -Setup
./Release.ps1
~~~

Setup downloads and verifies BepInEx 5.4.23.5 x64 and Archipelago.MultiClient.Net 6.7.1 and creates Runtime/Game. Release.ps1 compiles the client, runs the rules tests and writes the Windows ZIP, APWorld and YAML to source/build/Release. SpellcasterAP.exe starts the game.

See [test notes](source/tests/README.txt) for the optional tracker, career and generation tests.
