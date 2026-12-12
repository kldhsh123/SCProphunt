[![Github All Releases](https://img.shields.io/github/downloads/kldhsh123/SCProphunt/total.svg)](https://github.com/kldhsh123/SCProphunt/releases) [![Maintenance](https://img.shields.io/badge/Maintained%3F-yes-green.svg)](https://github.com/kldhsh123/SCProphunt/graphs/commit-activity) [![GitHub license](https://img.shields.io/github/license/kldhsh123/SCProphunt.svg)](https://github.com/kldhsh123/SCProphunt/blob/main/LICENSE)
<a href="https://github.com/kldhsh123/SCProphunt/releases"><img src="https://img.shields.io/github/v/release/kldhsh123/SCProphunt?include_prereleases&label=Release" alt="Releases"></a>
<a href="https://discord.gg/PyUkWTg"><img src="https://img.shields.io/discord/656673194693885975?color=%23aa0000&label=EXILED" alt="Support"></a>

# SCProphunt
An SCP:SL Exiled Plugin, Porting the PropHunt Gamemode From Garry's Mod as an Auto-Events-style Gamemode!

Originally made for `v13.3.1` of SCP:SL and `v8.4.3` of Exiled by **creepycats**.  
Fixed, upgraded, and adapted for **EXILED 9.15.3 ** and v14.2.9 SCP:SL by **kldhsh123**.

## What's New (Changes from Original)
- **Audio System**:
  - Prop taunt audio now follows the moving player (or plays at the locked prop position while in Free Cam).
- **Prop Free Cam Mode**:
  - Props receive an HE Grenade slot to toggle **Free Cam** (available after Hunters are released): locks the prop in place while letting the player fly around invisibly to scout.
  - While in Free Cam, the ghost player cannot interact with doors, elevators, lockers, or pickups, and cannot be hurt directly — Hunters can still damage and eliminate them by shooting or grenading the locked prop.
- **Map Voting Improvements**:
  - Removed Heavy Containment Zone from map voting (Light Containment Zone and Entrance Zone only).
  - Tied votes now randomly pick between Light Containment and Entrance Zone (50/50).

## Showcase
[Click To Watch on Youtube](http://www.youtube.com/watch?v=1za77upqP_A)

[![Plugin Showcase](http://img.youtube.com/vi/1za77upqP_A/0.jpg)](http://www.youtube.com/watch?v=1za77upqP_A "I Brought PROPHUNT to SCP: SECRET LABORATORY | Multiplayer Highlights")

## Features
- Props
    - Players only show up as Items to each other
    - Switch your Prop Item by Trying to Pick Up another Item
    - Switch to the Flashbang to Taunt on Command (after Hunters are released)
    - Switch to the HE Grenade to Toggle Free Cam (after Hunters are released)
    - Props automatically Taunt every Minute
    - Owners can add Custom Taunts if they Choose
    - Health and Size change depending on the Prop possessed
    - Non-player Prop Amounts scale with the number of players (More fake props when more players online)
    - Use Left-Alt/Noclip Key to Lock and Unlock your Prop's Rotation
- Hunters
    - Start with a FSP-9, COM-18, Grenade, Armor, and Infinite Ammo
    - After 30 seconds, Hunters are Released
    - Incorrect Guesses Penalize Hunters' Health
    - Killing Props will Let Hunters Regain their HP
    - Shooting the Player Props will give Hunters a hitmarker
    - Their inventory is full with coins to prevent trying to pick up Props
- Voting System : Vote before Each Round to choose whether the game is played in Light Containment or Entrance Zone (ties are broken randomly)
- Music and Sound Effects : Native `SpeakerToy` audio playback for background music, round end, and 3D positional taunts
- Customizable Taunt List
- Broadcast Hud : Features the number of Props and Hunters online
- Custom Killfeed : Stylized Killfeed using Hints to simulate the GMod Killfeed and announce when Hunters or Props die
- Doors and Pre-existing Items are Managed by the Game
- Items that existed before the game can randomly be removed and replaced after the game, presenting new playing fields each round

## Installation
Go to Releases and download the latest Zip file.

Extract the Zip, and Paste the Config and Plugins folders into your EXILED folder.

## Permissions
`SCProphunt.admin`

## Commands
**Make sure you Enable Round Lock before starting a round!**

REMOTE ADMIN:
- `propadmin start` : Starts a Prophunt Round. Lasts 8.5 minutes by Default
- `propadmin end/stop` : Ends a Prophunt Round Early
- `propadmin team <player> prop/hunter` : Force a Player to Join a Specific Team

## Translations
Translations for now are located in the Plugin Config. You can use these placeholder variables to represent game data

## License
This repository is a derivative work based on [creepycats/SCProphunt](https://github.com/creepycats/SCProphunt), originally licensed under the **MIT License** (preserved in [LICENSE-MIT](LICENSE-MIT)).

All modifications, additions, and the combined derivative work distributed from this repository are licensed under the **Apache License 2.0** (see [LICENSE](LICENSE) and [NOTICE](NOTICE)).
