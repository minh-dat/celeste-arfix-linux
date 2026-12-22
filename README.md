# Celeste any aspect ratio: native Linux port

Port of the Celeste mod from [SteamAnyAspectRatioMods](https://github.com/TLin-Y/SteamAnyAspectRatioMods) by TLin-Y (MIT) to the native Linux version of Celeste 1.4.0.0.

- `src/Celeste_ARFix.cs`: the original fix, almost unchanged (see `changes-to-Celeste_ARFix.diff`)
- `src/Boot.cs`: replaces the Windows loader and installs the fix before the first frame
- `src/Patcher.cs`: adds the call to `Boot.Start` in `Celeste.Main`, just before `Engine.RunWithLogging`

## Build
`./build.sh <game folder> <0Harmony.dll> <output folder>` with Mono 6.12 and [Harmony 2.2.2](https://github.com/pardeike/Harmony/releases/tag/v2.2.2.0) (`net45/0Harmony.dll`). Put the output in a **copy** of the game folder and start that copy with Steam's launch options.

No game files are included. Do not redistribute the patched `Celeste.exe`.

## Status
Tested on a Steam Deck at 1280x800: menus, fades, pause and parts of Chapter 5. Not tested: other chapters, cutscenes, other resolutions. Startup takes about 2 seconds longer.
