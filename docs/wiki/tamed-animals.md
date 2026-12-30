# Tamed Animals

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
