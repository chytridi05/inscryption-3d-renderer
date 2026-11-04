# inscryption-3d-renderer

- An Inscryption mod that displays cards using the 3D appearance associated with `CardInfo.temple`: paper cards for Nature, gravestones for Undead, disks for Tech, and wizard cards with 3D battle portraits for Wizard.

- The goal is to preserve these models and their animations when cards appear outside their original temple's scenes. This provides a presentation layer for mods that mix card temples; card pools, artwork and gameplay rules are handled by those mods.

- CURRENT VERSION NOT COMPATIBLE WITH INSCRYPTION API OR ANY OTHER MODS!

- Inspired by divisionbyz0rro's [Original Card Renderer](https://github.com/divisionbyz0rro/Infiniscryption/tree/main/DefaultRenderers), with automatic temple-based model selection, reusable model branches on each card, and native wizard portrait slots.

## Scope

Version 0.0.1 targets Act 1, Act 3, and the Grimora and Magnificus finale scenes. Act 2's pixel rendering is outside this project's scope. Giant prefab variants are currently selected only for `PlayableCard` types.
