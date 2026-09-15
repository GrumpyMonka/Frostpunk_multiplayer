# Frostpunk Multiplayer v0.1.4 — Steam P2P community test

Download `Frostpunk-Multiplayer-v0.1.4.zip`, extract it as its own folder, and
run `FrostpunkMultiplayerLauncher.exe`. Do not copy the mod into the Frostpunk
installation. Each player needs a separate Frostpunk installation and Steam
account; Sandboxie and same-PC two-instance helpers are not part of this release.

**Display mode:** Set Frostpunk to **Windowed**, not Fullscreen. The custom
TRADE and CHAT/SAVE overlay does not work in Fullscreen mode.

Both players open **Multiplayer → Steam**, enter each other's SteamID64, and
click Connect. The first to click becomes host. The host then selects Endless
or Story Scenario, map, and difficulty. The other player's game starts the same
selection automatically. Each player controls their own city.

This build supports two players and Frostpunk 1.6.1/1.6.2. Compatibility is
validated from engine code signatures at startup. Steam AppID 480 is used for
the community test transport. This is an experimental mod; expect bugs.

The archive contains a Valve-signed Steamworks redistributable for the network
bridge, but no Frostpunk game files or Sandboxie tools. See `README.txt` in the
ZIP and the [Player Guide](https://github.com/Fitchers/Frostpunk_multiplayer/blob/main/docs/PLAYER-GUIDE.md)
for setup, saving, and troubleshooting.

Verify the download using the accompanying `.zip.sha256` file or the
`SHA256SUMS.txt` manifest inside the ZIP.
