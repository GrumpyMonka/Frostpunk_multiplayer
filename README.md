# 🚨 Frostpunk Multiplayer — Steam P2P Community Test 🚨

**Multiplayer experiences for single-player games.**

This project adds a Steam P2P multiplayer layer to Frostpunk. Each player
controls an independent city. The host selects the map, scenario and difficulty;
the client receives the same selection and starts automatically.

> This is an experimental two-player community test build. Frostpunk and Steam
> are not included.

## Steam 1.6.2 · Windows build 20303936

This unofficial fork of [Fitchers/Frostpunk_multiplayer](https://github.com/Fitchers/Frostpunk_multiplayer)
adds a main menu profile for the October 20, 2025 Steam build and fixes a
launcher crash when checking the read-only status flag. Unknown builds
still have to pass the compatibility checks.

Tested on one PC with the installed Steam game. The compatibility test passed,
the game initialized the multiplayer menu and Steam connection panel, and the
launcher read the ready flag successfully. Two-PC play, trading and synchronized
saves still need testing.

[Инструкция на русском](docs/STEAM-RU.md)

## Install on Windows without compiling

[Download the Steam installer](https://github.com/GrumpyMonka/Frostpunk_multiplayer/releases/download/v0.1.4-steam.1/Frostpunk-Multiplayer-Steam-Setup.exe) · [Инструкция на русском](docs/STEAM-RU.md)

Save the installer in a writable folder outside the game directory. It creates a new
`Frostpunk-Multiplayer-Steam` folder next to itself. It downloads the original
v0.1.4 ZIP from Fitchers, verifies SHA-256, applies the two bundled updates and
checks every output file. For offline installation, put the original
`Frostpunk-Multiplayer-v0.1.4.zip` beside the installer. Existing folders are preserved.

Start Steam and run `FrostpunkMultiplayerLauncher.exe` from the new folder.
Use Windowed mode. This is an unsigned community build for Windows x64.
The installer source is in [installer/Setup.cs](installer/Setup.cs).

## Build from source on Windows

1. Download the mod ZIP from the [upstream v0.1.4 release](https://github.com/Fitchers/Frostpunk_multiplayer/releases/tag/v0.1.4).
   Keep the original folder as a backup and make a separate working copy outside the game directory.
2. Get [this fork's source ZIP](https://github.com/GrumpyMonka/Frostpunk_multiplayer/archive/refs/heads/main.zip)
   and extract it to a different directory. The source archive contains no game or mod executables.
3. With Visual Studio 2022, Desktop development with C++ and a Windows SDK installed,
   run the following command in PowerShell from the extracted source directory.

   ```powershell
   .\scripts\Build-FrostMenuMod.ps1
   ```

4. Close Frostpunk. Copy only `bin\FrostMenuMod.dll` and `bin\FrostpunkMultiplayerLauncher.exe`
   into the working copy from step 1, replacing those two files. Upstream checksums
   apply to the unmodified download. Leave the other files together.
5. Start Steam, then run `FrostpunkMultiplayerLauncher.exe` from the working copy.
   Look for `Steam 20303936 main menu verified.` in `FrostMenuMod.log` on this build.
   To return to the base game, close Frostpunk and start it directly in Steam.

Do not copy the mod files into the Frostpunk installation directory.
In Frostpunk's display settings, use **Windowed**, not Fullscreen: the custom
TRADE and CHAT/SAVE overlay does not work in Fullscreen. Sandboxie and the
same-PC two-copy test helpers are not part of the player release.

## Connect through Steam

1. Both players run the launcher and open **Multiplayer → Steam** in Frostpunk.
2. Each enters the other player's 17-digit SteamID64.
3. Both click **Connect**. The first player to click becomes the host.
4. The host chooses **Endless** or **Story Scenario**, a map and a difficulty.
5. The client receives the same map and difficulty and starts automatically.

Inside the game, **TRADE** handles resource transfers and **CHAT/SAVE** handles
chat and synchronized multiplayer saves. Pause and game speed are shared.

## Compatibility

Frostpunk 1.6.1 and 1.6.2 are supported. The launcher does not reject a game
because its whole-file hash differs; the injected mod resolves and validates
the required Liquid Engine functions from masked code signatures at runtime.
Unknown builds fail closed with the missing signature named in
`FrostMenuMod.log`.
Every player needs a separate Steam account and a separate Frostpunk install.
Steam AppID 480 is used for the test transport.

For the complete player guide, see [`docs/PLAYER-GUIDE.md`](docs/PLAYER-GUIDE.md).
For the downloaded package, see [`packaging/README.txt`](packaging/README.txt).

## Development

The known builds are covered by an offline compatibility test and runtime
signature validation. Reverse-engineering notes, protocol details and native
layout research are kept under `notes/`.
Build scripts are under `scripts/`. The player ZIP does not ship Frostpunk
assets or game data; it includes a Valve-signed Steamworks redistributable for
the network bridge.
