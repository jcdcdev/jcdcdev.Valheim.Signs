# Death Leaderboard

Displays the players with the most deaths on this world. Pass a second number to show a later part of the leaderboard, which is useful for tiling signs.

`{{deathBoard}}`

![In game screenshot of the Death Leaderboard sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/deaths-leaderboard.png)
![In game screenshot of the Death Leaderboard sign with start option](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/deaths-leaderboard-options.png)

| Option  | Description                                                            | Example                    | Example Output              |
|---------|------------------------------------------------------------------------|----------------------------|-----------------------------|
| `count` | The number of players to show<br/>Defaults to 3 if left blank          | `{{deathBoard 2}}`         | `1. JIM: 3`<br/>`2. MIJ: 1` |
| `start` | The second number sets the leaderboard position to start from<br/>Defaults to 1 if left blank | `{{deathBoard 2 4}}`       | `4. JIM: 3`<br/>`5. MIJ: 1` |

You can change each player's death by editing the `Offset` value stored in `BepInEx/config/jcdcdev.Valheim.Signs/death-leaderboard.json`
