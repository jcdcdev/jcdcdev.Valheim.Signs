# Storage Content

Displays the contents of storage such as chests.

`{{items}}`

![In game screenshot of the Storage Content sign](https://raw.githubusercontent.com/jcdcdev/jcdcdev.Valheim.Signs/main/docs/storage.png)

### Options

| Option          | Description                                                                                                            | Example               | Example Output              |
|-----------------|------------------------------------------------------------------------------------------------------------------------|-----------------------|-----------------------------|
| `s`             | Displays number of stacks                                                                                              | `{{items s}}`         | `WOOD: 3`<br>`IRON: 1`      |
| `l`             | Removes the label                                                                                                      | `{{items l}}`         | `10`<br>`5`                 |
| `t`             | Counts all items across all valid storage objects (supports name filters & search radius)                              | `{{items total}}`     | `COPPER: 10`                |
| `search_radius` | The search radius for the sign to find storage objects<br/>Defaults to the nearest storage object if left blank or < 1 | `{{items iron 5}}`    | `IRON: 10`                  |
| `item_name`     | Only displays the specified item name (supports multiple names)                                                        | `{{items wood iron}}` | `WOOD: 150` <br> `IRON: 20` |
| `edge`          | Places the sign on the edge of the search radius so the area extends behind the sign<br/>Requires a search radius | `{{items 5 edge}}`    | `WOOD: 150`                 |
