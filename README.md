## jcdcdev.Valheim.Signs

<img src="https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/icon.png" alt="jcdcdev.Valheim.Signs icon" height="150" align="right">

![GitHub Release](https://img.shields.io/github/v/release/jcdcdev/jcdcdev.Valheim.Signs?label&color=3c4834) [![Thunderstore Release](https://img.shields.io/badge/Install-Thunderstore-375a7f)](https://thunderstore.io/c/valheim/p/jcdcdev/Signs/) [![Nexus Mods Release](https://img.shields.io/badge/Install-Nexus%20Mods-b4762c)](https://www.nexusmods.com/valheim/mods/2881)

This is a BepInEx plugin for Valheim that allows you to configure signs to display in-game information.

Feel free to [suggest](https://github.com/jcdcdev/jcdcdev.Valheim.Signs/issues/new?assignees=&labels=enhancement&projects=&template=feature_request.yml&title=[Sign%20Suggestion]%20) other useful
signs!

## Features

Simply place any sign and set the text to one of the following options, e.g `{{onlineCount}}`.

- [Online Count](#online-count)
- [Death Count](#death-count)
- [Death Leaderboard](#death-leaderboard)
- [Total Server Deaths](#total-server-deaths)
- [Comfort](#comfort)
- [Stamina](#stamina)
- [Health](#health)
- [Skills](#skills)
- [Game Time](#game-time)
- [Actual Time](#actual-time)
- [Day Percentage](#day-percentage)
- [Night Countdown](#night-countdown)
- [Current Day](#current-day)
- [Sign Age](#sign-age)
- [Placed Day](#placed-day)
- [Smelter/Eitr Content](#smeltereitr-content)
- [Storage Content](#storage-content)
- [Animal Overcrowding](#animal-overcrowding)
- [Taming Data](#taming-data)
- [Tamed Animals](#tamed-animals)

### Online Count

Displays the current number of players online.

`{{onlineCount}}`

![In game screenshot of the Online Count sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/online-count.png)

### Death Count

Displays the current player's number of deaths on this world.

`{{deathCount}}`

![In game screenshot of the Death Count sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/deaths-count.png)

| Option     | Description                                                               | Example               | Example Output |
|------------|---------------------------------------------------------------------------|-----------------------|----------------|
| `playerId` | The player's name or ID.<br/>Defaults to the current player if left blank | `{{deathCount jcdc}}` | `3`            |

You can change each player's death by editing the `Offset` value stored in `BepInEx/config/jcdcdev.Valheim.Signs/death-leaderboard.json`

### Death Leaderboard

Displays the players with the most deaths on this world. Pass a second number to show a later part of the leaderboard, which is useful for tiling signs.

`{{deathBoard}}`

![In game screenshot of the Death Leaderboard sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/deaths-leaderboard.png)
![In game screenshot of the Death Leaderboard sign with start option](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/deaths-leaderboard-options.png)

| Option  | Description                                                            | Example                    | Example Output              |
|---------|------------------------------------------------------------------------|----------------------------|-----------------------------|
| `count` | The number of players to show<br/>Defaults to 3 if left blank          | `{{deathBoard 2}}`         | `1. JIM: 3`<br/>`2. MIJ: 1` |
| `start` | The second number sets the leaderboard position to start from<br/>Defaults to 1 if left blank | `{{deathBoard 2 4}}`       | `4. JIM: 3`<br/>`5. MIJ: 1` |

You can change each player's death by editing the `Offset` value stored in `BepInEx/config/jcdcdev.Valheim.Signs/death-leaderboard.json`

### Total Server Deaths

Displays the total number of deaths on this world.

`{{totalDeaths}}`

![In game screenshot of the Total Server Deaths sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/deaths-total.png)

| Option | Description       | Example             | Example Output |
|--------|-------------------|---------------------|----------------|
| `l`    | Removes the label | `{{totalDeaths l}}` | `3`            |

### Comfort

Displays the current comfort level of the player.

`{{comfort}}`

![In game screenshot of the Comfort sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/comfort.png)

### Stamina

Displays the current stamina level of the player.

`{{stamina}}`

![In game screenshot of the Comfort sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/stamina.png)

### Health

Displays the current health level of the player.

`{{health}}`

![In game screenshot of the Health sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/health.png)

## Skills

Displays the skill level of a player.

`{{skill bows}}`

![In game screenshot of the Skills sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/skill.png)
![In game screenshot of the Skills with Label & Emoji sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/skill-options.png)

#### Skills

- Axes
- Blocking
- BloodMagic
- Bows
- Clubs
- Crossbows
- ElementalMagic
- Fishing
- Jump
- Knives
- Pickaxes
- Polearms
- Ride
- Run
- Sneak
- Spears
- Swim
- Swords
- Unarmed
- WoodCutting

#### Options

| Option     | Description                                                               | Example                | Example Output |
|------------|---------------------------------------------------------------------------|------------------------|----------------|
| `emoji`    | Adds an emoji                                                             | `{{skill bows emoji}}` | `🏹 100`       |
| `label`    | Adds a label                                                              | `{{skill bows label}}` | `Bows 100`     |
| `playerId` | The player's name or ID.<br/>Defaults to the current player if left blank | `{{skill bows jcdc}}`  | `100`          |

### Game Time

Displays the current in-game time.

`{{gameTime}}`

![In game screenshot of the Game Time sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/game-time.png)
![In game screenshot of the Game Time Emoji sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/emoji-clock.png)

#### Options

| Option  | Description               | Example              | Example Output |
|---------|---------------------------|----------------------|----------------|
| `12`    | Outputs in 12 hour format | `{{gameTime 12}}`    | `12:00 AM`     |
| `s`     | Adds seconds to the time  | `{{gameTime s}}`     | `12:00:00`     |
| `emoji` | Outputs as an emoji       | `{{gameTime emoji}}` | `🕛`           |

### Actual Time

Displays the current time.

`{{actualTime}}`

![In game screenshot of the Actual Time sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/time.png)

#### Options

| Option  | Description                | Example              | Example Output            |
|---------|----------------------------|----------------------|---------------------------|
| `12`    | Outputs in 12 hour format  | `{{actualTime 12}}`  | `12:00 AM`                |
| `s`     | Adds seconds to the time   | `{{actualTime s}}`   | `12:00:00`                |
| `f`     | Outputs full date and time | `{{actualTime f}}`   | `06 September 2024 09:08` |
| `g`     | Outputs date and time      | `{{actualTime g}}`   | `06/09/2024 09:08`        |
| `emoji` | Outputs as an emoji        | `{{gameTime emoji}}` | `🕛`                      |

### Day Percentage

Displays the current day percentage.

`{{dayPercentage}}`

![In game screenshot of the Day Percentage sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/day-percent.png)

### Night Countdown

Displays the (real) time in minutes until the night.

`{{nightCountdown}}`

![In game screenshot of the Night Countdown sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/night-countdown.png)

#### Options

| Option | Description              | Example                | Example Output |
|--------|--------------------------|------------------------|----------------|
| `s`    | Adds seconds to the time | `{{nightCountdown s}}` | `02:12`        |

### Current Day

Displays the current in-game day number.

`{{currentDay}}`

Example output: `8`

![In game screenshot of the Current Day sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/current-day.png)

#### Options

| Option  | Description      | Example                | Example Output |
|---------|------------------|------------------------|----------------|
| `label` | Adds a day label | `{{currentDay label}}` | `Day 8`        |

### Sign Age

Displays the number of in-game days since the sign was placed, useful for tracking time between visits. The placement time is kept if the sign text is changed later.

`{{signAge}}`

Example output: `3`

![In game screenshot of the Sign Age sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/sign-age.png)

| Option  | Description      | Example             | Example Output |
|---------|------------------|---------------------|----------------|
| `label` | Adds a day label | `{{signAge label}}` | `3 days`       |

### Placed Day

Displays the in-game day when the sign was placed. Supports the same date and time formatters as [Actual Time](#actual-time). The placement day and timestamp are kept if the sign text is changed later.

`{{placedDay}}`

Example output: `3`

![In game screenshot of the Placed Day sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/placed-day.png)
![In game screenshot of the Placed Day with timestamp](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/placed-day-options.png)

#### Options

| Option  | Description                | Example               | Example Output           |
|---------|----------------------------|-----------------------|--------------------------|
| `label` | Adds a day label           | `{{placedDay label}}` | `Day 3`                  |
| `12`    | Outputs in 12 hour format  | `{{placedDay 12}}`    | `6:03 PM`                |
| `s`     | Adds seconds to the time   | `{{placedDay s}}`     | `18:03:02`               |
| `f`     | Outputs full date and time | `{{placedDay f}}`     | `29 December 2026 18:03` |
| `g`     | Outputs date and time      | `{{placedDay g}}`     | `29/12/2026 18:03`       |
| `emoji` | Outputs as an emoji        | `{{placedDay emoji}}` | `🕕`                      |

### Smelter/Eitr Content

Displays the contents of the nearest smelter or eitr.

`{{smelterContent}}`

![In game screenshot of the Smelter Content sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/smelter.png)

#### Options

| Option | Description        | Example                | Example Output |
|--------|--------------------|------------------------|----------------|
| `l`    | Removes the label  | `{{smelterContent l}}` | `10`<br>`5`    |
| `f`    | Only displays fuel | `{{smelterContent f}}` | `WOOD: 10`     |
| `o`    | Only displays ore  | `{{smelterContent o}}` | `COPPER: 5`    |

### Storage Content

Displays the contents of storage such as chests.

`{{items}}`

![In game screenshot of the Storage Content sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/storage.png)

#### Options

| Option          | Description                                                                                                            | Example               | Example Output              |
|-----------------|------------------------------------------------------------------------------------------------------------------------|-----------------------|-----------------------------|
| `s`             | Displays number of stacks                                                                                              | `{{items s}}`         | `WOOD: 3`<br>`IRON: 1`      |
| `l`             | Removes the label                                                                                                      | `{{items l}}`         | `10`<br>`5`                 |
| `t`             | Counts all items across all valid storage objects (supports name filters & search radius)                              | `{{items total}}`     | `COPPER: 10`                |
| `search_radius` | The search radius for the sign to find storage objects<br/>Defaults to the nearest storage object if left blank or < 1 | `{{items iron 5}}`    | `IRON: 10`                  |
| `item_name`     | Only displays the specified item name (supports multiple names)                                                        | `{{items wood iron}}` | `WOOD: 150` <br> `IRON: 20` |
| `edge`          | Places the sign on the edge of the search radius so the area extends behind the sign<br/>Requires a search radius | `{{items 5 edge}}`    | `WOOD: 150`                 |

### Animal Overcrowding

Displays the number of tamed animals within a radius against Valheim's breeding limit, useful for managing breeding pens. Shows a red `OVERCROWDED` warning when the count exceeds the limit.

`{{animalLimit}}`

![In game screenshot of the Animal Overcrowding sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/animal-overcrowding.png)

| Option    | Description                                                                                                      | Example                         | Example Output              |
|-----------|------------------------------------------------------------------------------------------------------------------|---------------------------------|-----------------------------|
| `radius`  | The search radius around the sign<br/>Defaults to the species' Valheim breeding range (`m_totalCheckRange`)      | `{{animalLimit}}`               | `BOAR 8 / 5`<br/>`OVERCROWDED` |
| `limit`   | The maximum number of tamed animals<br/>Defaults to the species' Valheim breeding cap (`m_maxCreatures`)         | `{{animalLimit boar}}`          | `8 / 5`<br/>`OVERCROWDED`   |
| `species` | Optional species filter, for example `boar` or `wolf`                                                           | `{{animalLimit wolf}}`          | `1 / 4`                     |
| `edge`    | Places the sign on the edge of the radius so the area extends behind the sign<br/>Defaults to centred on the sign | `{{animalLimit 3 5 boar edge}}` | `2 / 5`                     |

Without `species`, each species is checked against its own breeding cap and range and the sign shows the worst species with its name. Providing `radius` or `limit` overrides Valheim's values.

### Taming Data

Displays taming information for the nearest animal, including its status, taming progress and time remaining.

`{{taming}}`

![In game screenshot of the Taming Data sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/taming.png)

See the [wiki](https://thunderstore.io/c/valheim/p/jcdcdev/Signs/wiki/) for Taming Data screenshots, status details and more examples.

| Option   | Description                                                        | Example              | Example Output                     |
|----------|--------------------------------------------------------------------|----------------------|------------------------------------|
| `radius` | The search radius around the sign<br/>Defaults to 10              | `{{taming 10}}`      | `BOAR TAMING`<br/>`53% (14m 9s)` |
| `species` | Optional species filter, for example `boar` or `wolf`             | `{{taming 10 wolf}}` | `WOLF`<br/>`TAMED`                 |
| `edge`    | Places the sign on the edge of the search radius so the area extends behind the sign<br/>Defaults to centred on the sign | `{{taming 10 boar edge}}` | `BOAR TAMING`<br/>`53% (14m 9s)` |

### Tamed Animals

Displays the number of tamed animals within a radius. Use `offspring` to also show how many are offspring.

`{{tamedAnimals}}`

![In game screenshot of the Tamed Animals sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/tamed-animals.png)

| Option      | Description                                                                       | Example                          | Example Output                         |
|-------------|-----------------------------------------------------------------------------------|----------------------------------|----------------------------------------|
| `radius`    | The search radius around the sign<br/>Defaults to 10                             | `{{tamedAnimals 10}}`            | `Tamed: 9`                             |
| `species`   | Optional species filter, for example `boar` or `wolf`                            | `{{tamedAnimals 10 boar}}`       | `Tamed: 8`                             |
| `offspring` | Adds an offspring count line                                                      | `{{tamedAnimals 10 boar offspring}}` | `Tamed: 8`<br/>`Offspring: 2`          |
| `edge`      | Places the sign on the edge of the radius so the area extends behind the sign<br/>Defaults to centred on the sign | `{{tamedAnimals 10 boar edge}}` | `Tamed: 8` |

Offspring are detected from each species' procreation offspring prefab, for example `Boar_piggy`, `Wolf_cub` and `Lox_Calf`.

## Hover highlights

When hovering a supported sign, the mod can show a search radius ring and highlight the selected storage, smelter or animal. Configure this in `BepInEx/config/jcdcdev.Valheim.Signs.cfg` under `[Hover]`.

| Mode | Description |
|------|-------------|
| `Always` | Show the area ring and target highlight whenever you hover a supported sign. This is the default. |
| `Hammer` | Only show the area ring and target highlight while holding the Hammer and aiming at a supported sign. |
| `Off` | Never show the area ring or target highlight. |

See the [wiki](https://thunderstore.io/c/valheim/p/jcdcdev/Signs/wiki/) for screenshots and examples of each Hover mode.

## Installation

This mod **must** be installed on the server and all clients to work.
Players will not be able to join the server/your game if they do not have the mod installed.

_If you're using a mod installer, you can likely ignore this section._

### Installation

#### Install BepInEx

- Download [BepInEx](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/),
- Extract everything inside `BepInEx_Valheim` into your Valheim folder
    - e.g `C:/<PathToYourSteamLibrary>/steamapps/common/Valheim`

#### Install jcdcdev.Valheim.Signs

- Download the mod
- Extract the ZIP
- Place the `jcdcdev.Valheim.Signs` folder into `BepInEx/plugins` of your Valheim folder.
