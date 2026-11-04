# 3D Card Renderer

- An Inscryption mod that displays cards using the 3D appearance associated with `CardInfo.temple`: paper cards for Nature, gravestones for Undead, disks for Tech, and wizard cards with 3D battle portraits for Wizard.

- The goal is to preserve these models and their animations when cards appear outside their original temple's scenes. This provides a presentation layer for mods that mix card temples; card pools, artwork and gameplay rules are handled by those mods.

## Relationship to Original Card Renderer

This project follows the native-temple rendering idea of divisionbyz0rro's [Original Card Renderer (DefaultRenderers in Infiniscryption)](https://github.com/divisionbyz0rro/Infiniscryption/tree/main/DefaultRenderers). The two projects share that goal, with different implementations:

| Aspect | Original DefaultRenderers | This project |
| --- | --- | --- |
| Appearance selection | Configuration, global activation requests and card properties such as `Renderer.OverrideTemple`. | Automatically selects the model from `CardInfo.temple` when card info is assigned. |
| Model management | Selects temple-specific prefabs and rebuilds selectable card contents when needed. | Keeps temple model branches and animation controllers on the same card, creates missing models on demand, and switches their visibility and card bindings. |
| Wizard portraits | Uses an `OnboardWizardCardModel` appearance behaviour with custom combat handling outside the wizard scene. | Integrates the game's wizard portrait slot manager and portrait slots into other battle scenes. |

## Scope

Version 0.0.1 targets Act 1, Act 3, and the Grimora and Magnificus finale scenes. Act 2's pixel rendering is outside this project's scope. Giant prefab variants are currently selected only for `PlayableCard` types.
