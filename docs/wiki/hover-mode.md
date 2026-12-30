# Hover mode

Hover mode adds client-side visual helpers when you look at a supported sign.

- A cyan ring shows the sign's search radius.
- A gold pulsing ring and glow highlights the storage container or smelter selected by the sign.

The visuals are client-side only. They do not change the sign text or any server data.

## Configuration

Hover mode is configured in `BepInEx/config/jcdcdev.Valheim.Signs.cfg` under `[Hover]`:

```ini
[Hover]
Mode = Always
```

| Mode | Description |
|------|-------------|
| `Always` | Show hover visuals whenever you hover a supported sign. This is the default. |
| `Hammer` | Only show hover visuals while holding the Hammer and aiming at a supported sign. |
| `Off` | Never show hover visuals. |

When using `Hammer` mode, Valheim hides the normal sign hover text while the Hammer is held. The mod uses its own look detection so the visuals still appear while aiming at a supported sign with the Hammer equipped.

## What each sign shows

| Sign | Area ring | Target highlight |
|------|-----------|------------------|
| `{{items 3}}` | Yes, a cyan ring around the sign | Yes, every storage container inside the radius gets a gold ring and glow |
| `{{items}}` | No | Yes, the nearest storage container gets a gold ring and glow |
| `{{smelterContent}}` | No | Yes, the nearest smelter within the smelter radius gets a gold ring and glow |
| Other signs such as `{{onlineCount}}` | No | No |
| `{{animalLimit 10 5}}` | Yes, a cyan ring around the sign | No |
| `{{tamedAnimals 4 offspring}}` | Yes, a cyan ring around the sign | No |
| `{{taming}}` | No | Yes, the nearest animal gets a gold ring and glow |

### Storage with radius

`{{items 3}}` shows the cyan search area and highlights every container inside it.

![Storage sign with radius showing cyan area ring and two highlighted containers](../hover-always-items-radius.png)

### Storage without radius

`{{items}}` selects only the nearest container, so no area ring is shown. Only the selected container is highlighted.

![Storage sign without radius highlighting the nearest container](../hover-always-items-nearest.png)

### Smelter content

`{{smelterContent}}` targets the nearest smelter within the smelter radius. The selected smelter is highlighted with a gold ring and glow.

![Smelter content sign highlighting the nearest smelter](../hover-always-smelter.png)

### Signs without an area or target

Signs such as `{{onlineCount}}` have nothing to highlight, so no hover visuals are drawn.

![Online count sign with no hover visuals](../hover-always-no-area.png)

### Animal overcrowding

`{{animalLimit 10 5 boar}}` shows the cyan search area around the sign. The animals themselves are not highlighted.

![Animal overcrowding sign with the cyan area ring](../hover-always-animal-limit.png)

### Tamed animals

`{{tamedAnimals 4 offspring}}` shows the cyan search area around the sign. The animals themselves are not highlighted.

![Tamed animals sign with the cyan area ring](../hover-always-tamed-animals-all.png)

### Taming data

`{{taming}}` highlights the nearest animal with a gold ring and glow. See [Taming Data](taming-data.md) for more screenshots with animals.

![Taming data sign highlighting the nearest animal](../hover-always-taming.png)

## Centre and edge radius

By default the search radius is centred on the sign. Add `edge` to place the sign on the edge of the radius instead, so the circle extends behind the sign. This is useful when the sign is mounted on the outside wall of a pen.

The examples below use `{{animalLimit 3 5 boar}}` and `{{animalLimit 3 5 boar edge}}` with three boars in front of the sign and two behind it.

![Radius centred on the sign, counting three boars](../hover-radius-center.png)

![Radius starting at the sign and extending behind it, counting two boars](../hover-radius-edge.png)

## Mode combinations

| Mode and state | `{{items 3}}` | `{{items}}` | `{{smelterContent}}` | `{{animalLimit}}` | `{{tamedAnimals}}` | `{{taming}}` | Other signs |
|----------------|---------------|-------------|----------------------|-------------------|--------------------|--------------|-------------|
| `Always`, hovering | Area ring and container highlights | Container highlight | Smelter highlight | Area ring | Area ring | Animal highlight | None |
| `Always`, not hovering | None | None | None | None | None | None | None |
| `Hammer`, holding the Hammer and aiming at the sign | Area ring and container highlights | Container highlight | Smelter highlight | Area ring | Area ring | Animal highlight | None |
| `Hammer`, not holding the Hammer | None | None | None | None | None | None | None |
| `Off` | None | None | None | None | None | None | None |

### Always

Hovering a supported sign shows the visuals immediately. Looking away hides them.

![Items 3 sign with hover visuals active](../hover-always-items-radius.png)

![Items 3 sign while looking away from it](../hover-not-hovering.png)

### Hammer

With the Hammer in your right hand, aim at a supported sign to show the same visuals as `Always`.

![Items 3 sign while holding the Hammer](../hover-hammer-held.png)

Without the Hammer, only the normal sign hover text is shown and no visuals appear.

![Items 3 sign without the Hammer](../hover-hammer-not-held.png)

### Off

All hover visuals are disabled.

![Items 3 sign with hover mode off](../hover-off.png)
