# Death Count

Displays the current player's number of deaths on this world.

`{{deathCount}}`

![In game screenshot of the Death Count sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/deaths-count.png)

| Option     | Description                                                               | Example               | Example Output |
|------------|---------------------------------------------------------------------------|-----------------------|----------------|
| `playerId` | The player's name or ID.<br/>Defaults to the current player if left blank | `{{deathCount jcdc}}` | `3`            |

You can change each player's death by editing the `Offset` value stored in `BepInEx/config/jcdcdev.Valheim.Signs/death-leaderboard.json`
