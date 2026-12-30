# Server FAQ

Answers to common questions from server owners and players.

## Does everyone need the mod?

Yes. The mod must be installed on the server and on every client. Players without the mod cannot join the server, and players with a different mod version may be disconnected.

## Do I need a new world?

No. You can add the mod to an existing world and use signs that are already placed.

## Can I change an existing sign into a dynamic sign?

Yes. Place a sign and set its text to a sign token such as `{{onlineCount}}`. Changing the text of an existing sign does not require a new sign.

## Will changing a sign's token reset its placement data?

No. `{{signAge}}` and `{{placedDay}}` keep the original sign placement time when the sign text is changed later.

## Where is the config file?

The config file is at `BepInEx/config/jcdcdev.Valheim.Signs.cfg`.

Useful settings include `[Hover] Mode` for hover highlights and `[Animals] MaxRadius` for animal search radii.

## Why is my sign not updating?

Check the sign text is a valid token from the sign list on the [About](../../README.md) page. Signs only see objects that are loaded near the sign. Hovering a supported sign can help show its search area and target.

## Why does a storage or smelter sign show nothing?

The sign looks for a nearby storage container or smelter. Move the sign closer to the target or use a search radius for storage signs. See [Storage Content](storage-content.md) and [Smelter/Eitr Content](smeltereitr-content.md).

## Why does an animal sign show a different count?

Animal signs only count loaded animals within their search radius. `{{animalLimit}}` uses Valheim's breeding cap and breeding range for each species by default. See [Animal Overcrowding](animal-overcrowding.md), [Taming Data](taming-data.md) and [Tamed Animals](tamed-animals.md).

## How do I report a bug or request a sign?

Report bugs on [GitHub](https://github.com/jcdcdev/jcdcdev.Valheim.Signs/issues/new?template=bug.yml) and request new signs using the [sign request form](https://github.com/jcdcdev/jcdcdev.Valheim.Signs/issues/new?template=sign_request.yml).

In game, type `/suggest <what the sign should show>` in chat to open a pre-filled sign request on GitHub. You can also use `/suggest <sign name>: <what it should show>` to prefill the sign name separately.

## Where can I see examples?

See the [Showcase](showcase.md) page for screenshots of signs in use and the [Hover Mode](hover-mode.md) guide for search area rings and target highlights.
