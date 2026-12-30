# Nuzlocke Companion

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4) ![WinForms](https://img.shields.io/badge/UI-WinForms-blue) ![PKHeX.Core](https://img.shields.io/badge/PKHeX.Core-25.11-red) ![License: GPL v3](https://img.shields.io/badge/License-GPLv3-green)

Desktop companion app for a scored **Pokémon Ultra Sun / Ultra Moon Nuzlocke event**. It runs next to a [custom 3DS emulator](https://github.com/ivo708/AzaharPlusAutoNuzlocke) that enforces the Nuzlocke rules, and turns the points players earn into rewards by **reading and editing the game's save file** with [PKHeX.Core](https://github.com/kwsch/PKHeX).

## Features

- **Gacha:** spend points on rolls from tiered, weighted pools; animated roll screen rendered with SkiaSharp layers.
- **Shop:** buy items with points; they are written straight into the bag of the save file.
- **Achievements:** unlocked from save-file progress and event flags, each with its own reward.
- **Roulette, Day Care and Wonder Trade:** mini-games that generate legal Pokémon (species, ability, nature, moves) and insert them into the player's boxes.
- **Pokémon viewer and PokéPaste export:** browse the team and boxes and export them in Showdown format.
- **Online sync:** uploads each player's points, deaths and badges to a MySQL leaderboard and claims rewards granted by the organisers.
- **Auto-updater:** checks a remote `version.json`, downloads the patch and replaces itself with progress reporting.
- **Integrity checks:** the save and points files shared with the emulator are encrypted and hash-checked so they cannot be edited by hand.

## How it works

```
Emulator (C++) ──writes──► save file + points file ◄──reads/edits── Nuzlocke Companion (C#)
                                                                         │
                                                                         └──► MySQL (leaderboard, rewards)
```

The app decrypts the save, loads it with `PKHeX.Core` (`SAV7USUM`), applies the change (items, Pokémon, flags), re-encrypts it and writes it back while the emulator is closed.

## Project layout

| Folder | Contents |
| --- | --- |
| `src/BxnnyLocke/Views` | One WinForms view per screen (gacha, shop, achievements, roulette, day care, Wonder Trade, viewer...) |
| `src/BxnnyLocke/Controls` | Custom controls and the layered gacha animation canvas |
| `src/BxnnyLocke/Services` | Config, database, rewards, gacha pools, updater, logging, theming |
| `src/BxnnyLocke/Resources` | Sprites, gacha pools, shop items and achievement definitions |

## Configuration

In `src/BxnnyLocke/`, copy `appsettings.example.json` to `appsettings.json` and fill in the database and update server. The file is git-ignored; if present at build time it is embedded into the executable, and a copy next to the `.exe` overrides it. With an empty `UpdateUrl` the updater is disabled.

## Building

```bash
dotnet build -c Release
# single-file executable:
dotnet publish -c Release
```

Requires the .NET 10 SDK on Windows. In Debug builds, set `NUZLOCKE_DATA_DIR` to the folder that contains the emulator.

## License

GPLv3, because it links [PKHeX.Core](https://github.com/kwsch/PKHeX) (GPLv3). Pokémon names, sprites and related assets belong to Nintendo, Game Freak and The Pokémon Company.
