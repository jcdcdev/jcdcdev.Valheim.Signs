# Actual Time

Displays the current time.

`{{actualTime}}`

![In game screenshot of the Actual Time sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/time.png)

### Options

| Option  | Description                | Example              | Example Output            |
|---------|----------------------------|----------------------|---------------------------|
| `12`    | Outputs in 12 hour format  | `{{actualTime 12}}`  | `12:00 AM`                |
| `s`     | Adds seconds to the time   | `{{actualTime s}}`   | `12:00:00`                |
| `f`     | Outputs full date and time | `{{actualTime f}}`   | `06 September 2024 09:08` |
| `g`     | Outputs date and time      | `{{actualTime g}}`   | `06/09/2024 09:08`        |
| `emoji` | Outputs as an emoji        | `{{gameTime emoji}}` | `🕛`                      |
