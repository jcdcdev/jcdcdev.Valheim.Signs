# Taming Data

Displays taming information for the nearest animal, including whether it is tamed, its current status, taming progress and time remaining.

`{{taming}}`

## Screenshots

`{{taming}}` highlights the nearest untamed boar and shows its taming progress:

![Taming Data sign with an untamed boar highlighted](../taming-data-boar.png)

`{{taming 10 wolf}}` filters to wolves and highlights the nearest wolf:

![Taming Data sign with an untamed wolf highlighted](../taming-data-wolf.png)

A hungry boar shows the `HUNGRY` status. Taming is paused, so progress and the timer are not shown:

![Taming Data sign with a hungry boar highlighted](../taming-data-hungry-paused.png)

A frightened boar shows the `FRIGHTENED` status. Taming is paused, so progress and the timer are not shown:

![Taming Data sign with a frightened boar highlighted](../taming-data-frightened-paused.png)

## Options

| Option    | Description                                                    | Example              | Example Output                           |
|-----------|----------------------------------------------------------------|----------------------|------------------------------------------|
| `radius`  | The search radius around the sign<br/>Defaults to 10          | `{{taming 10}}`      | `BOAR TAMING`<br/>`53% (14m 9s)`         |
| `species` | Optional species filter, for example `boar` or `wolf`         | `{{taming 10 wolf}}` | `WOLF TAMING`<br/>`37% (18m 48s)`        |
| `edge`    | Places the sign on the edge of the search radius so the area extends behind the sign<br/>Defaults to centred on the sign | `{{taming 10 boar edge}}` | `BOAR TAMING`<br/>`53% (14m 9s)` |

Progress percentage and time remaining are only shown while the animal is actively `TAMING`. Paused states such as `HUNGRY` and `FRIGHTENED` show just the animal and status.

Use `edge` to move the search area behind the sign. This is useful when the sign is mounted on the outside wall of a pen.

The maximum search radius is controlled by `[Animals] MaxRadius` in the config file and defaults to 64.

## Statuses

The sign uses the following statuses:

- `TAMING`: the animal is being tamed, with progress percentage and time remaining
- `TAMED`: the animal is fully tamed
- `HUNGRY`: the animal needs food to continue taming; progress and time are hidden
- `FRIGHTENED`: the animal is alerted and taming is paused; progress and time are hidden

Valheim's own hover text calls the in-progress state "Acclimatizing", but the sign uses "Taming" to match the sign name.

## Hover highlight

While hovering the sign, the nearest animal is highlighted with a gold ring and glow. See [Hover mode](hover-mode.md) for details.
