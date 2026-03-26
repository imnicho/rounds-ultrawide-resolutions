# ROUNDS Ultrawide Resolutions

A BepInEx mod for **ROUNDS** that adds ultrawide and custom resolution support to the game's settings.

## Features

- Injects additional resolution options into the game's resolution dropdown
- Supports modern ultrawide and super ultrawide resolutions:
  - 2560x1080 (21:9)
  - 2560x1440 (16:9 QHD)
  - 3440x1440 (21:9 UWQHD)
  - 3840x1080 (32:9)
  - 3840x1600 (21:9 UWQHD+)
  - 3840x2160 (4K)
  - 5120x1440 (32:9 Super Ultrawide)
  - 5120x2160 (5K Ultrawide)
  - 7680x2160 (Dual 4K)
- Custom resolution input via config file
- In-game resolution picker overlay (press **F8**)
- Persists selected resolution across sessions
- Automatically applies saved resolution on game launch

## Installation

1. Install [BepInEx 5.x](https://github.com/BepInEx/BepInEx/releases) for ROUNDS
2. Copy `UltrawideResolutions.dll` to `BepInEx/plugins/UltrawideResolutions/`
3. Launch the game

## Usage

### In-Game Overlay
Press **F8** to open the resolution picker overlay. Select a preset or enter a custom resolution.

### Config File
After first launch, a config file is created at:
```
BepInEx/config/com.nicho.rounds.ultrawideresolutions.cfg
```

Available options:
| Setting | Default | Description |
|---------|---------|-------------|
| `Custom/Width` | 0 | Custom resolution width (0 = disabled) |
| `Custom/Height` | 0 | Custom resolution height (0 = disabled) |
| `General/ApplyOnLaunch` | true | Auto-apply saved resolution on launch |
| `General/ToggleGuiKey` | F8 | Key to toggle the overlay |

## Building from Source

Requires Mono (mcs compiler). Place the following in `lib/`:
- `Assembly-CSharp.dll` (from ROUNDS game files)

Run:
```bash
./build.sh
```

## Disclaimer

This is a **cosmetic-only** client-side mod. It does not modify gameplay, networking, player state, or physics. It is safe for use in multiplayer — no desync or unfair advantage is possible.

## License

MIT
