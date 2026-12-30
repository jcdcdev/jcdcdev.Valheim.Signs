# Animal Overcrowding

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
