# Placed Day

Displays the in-game day when the sign was placed. Supports the same date and time formatters as [Actual Time](#actual-time). The placement day and timestamp are kept if the sign text is changed later.

`{{placedDay}}`

Example output: `3`

![In game screenshot of the Placed Day sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/placed-day.png)
![In game screenshot of the Placed Day with timestamp](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/placed-day-options.png)

### Options

| Option  | Description                | Example               | Example Output           |
|---------|----------------------------|-----------------------|--------------------------|
| `label` | Adds a day label           | `{{placedDay label}}` | `Day 3`                  |
| `12`    | Outputs in 12 hour format  | `{{placedDay 12}}`    | `6:03 PM`                |
| `s`     | Adds seconds to the time   | `{{placedDay s}}`     | `18:03:02`               |
| `f`     | Outputs full date and time | `{{placedDay f}}`     | `29 December 2026 18:03` |
| `g`     | Outputs date and time      | `{{placedDay g}}`     | `29/12/2026 18:03`       |
| `emoji` | Outputs as an emoji        | `{{placedDay emoji}}` | `🕕`                      |
