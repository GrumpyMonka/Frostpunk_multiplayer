🚨 FROSTPUNK MULTIPLAYER — STEAM P2P COMMUNITY TEST 🚨

Turn Frostpunk into a shared survival experience: every player controls an
independent city, while the host controls the map, difficulty and start.

THIS IS A TEST BUILD

Official source
---------------
https://github.com/Fitchers/Frostpunk_multiplayer

This release is built as ordinary native Windows files without an executable
packer, obfuscator, password-protected archive or self-extracting wrapper.
SHA256SUMS.txt contains the checksum of every included file.

Requirements
------------
- Windows 10/11 64-bit.
- Frostpunk 1.6.1 or 1.6.2. The mod validates engine code signatures at startup.
- Steam installed and online.
- One different Steam account per player. AppID 480 is used automatically.
- Every player owns and installs Frostpunk separately.
- Frostpunk must run in WINDOWED mode. The custom TRADE / CHAT/SAVE overlay
  does not work in Fullscreen mode. Set Windowed before connecting.

Install
-------
1. Extract this entire folder. Keep the EXE and DLL files together.
2. Do not copy these files into the Frostpunk folder.
3. Run FrostpunkMultiplayerLauncher.exe. It starts Frostpunk and loads the mod.
   If Frostpunk is already open, it attaches to that process.
4. In the game's display settings select Windowed, not Fullscreen. Restart
   Frostpunk if the display-mode change does not take effect immediately.

Start a Steam P2P game
----------------------
1. Both players open Multiplayer in the Frostpunk main menu and select Steam.
2. Each player enters the other player's 17-digit SteamID64.
3. Both click Connect. The first player to click Connect becomes the host.
4. The host chooses Endless or Story Scenario, selects the map and difficulty,
   then starts the game.
5. The client receives the same map and difficulty and starts automatically.
6. Each player controls their own city. Open TRADE for resource transfers and
   CHAT/SAVE for chat and synchronized saves.

Saving and continuing
---------------------
The host types a save name such as survival. The multiplayer save is stored as
survival_multiplayer. The same name is used for every connected player. To
continue later, start both games, connect again and load the matching
multiplayer save through CHAT/SAVE.

Current limits
--------------
- Two players are supported in this community build.
- Frostpunk 1.6.1 and 1.6.2 are covered by the compatibility scanner.
- The ZIP does not include Frostpunk game files or Sandboxie. It includes a
  Valve-signed Steamworks redistributable used by the network bridge.
- The current build is for testing with friends; expect bugs and report them
  in the Discord channel.

Troubleshooting
---------------
- If compatibility scanning fails, send FrostMenuMod.log to the developer; it
  names the engine signature that could not be resolved safely.
- If Steam P2P cannot connect, confirm both accounts are online and that the
  two SteamID64 values were entered correctly.
- Restart both game processes after replacing the mod files.
- If TRADE or CHAT/SAVE is hidden or unresponsive, switch Frostpunk to
  Windowed mode. Fullscreen is not supported by the custom overlay.
- Do not disable Windows Defender or add a broad antivirus exclusion. If a file
  is blocked, report the exact detection name and its SHA-256 on the project's
  GitHub issue tracker so the build can be reviewed and submitted as a possible
  false positive.
