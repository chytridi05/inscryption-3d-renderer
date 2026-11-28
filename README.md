# 3DRenderer

- An Inscryption mod that displays cards using the 3D appearance associated with `CardInfo.temple`: paper cards for Nature, gravestones for Undead, disks for Tech, and wizard cards with 3D battle portraits for Wizard.

- The mod aims to preserve native card models, animations, and normal gameplay across supported 3D scenes when used on its own.

- InscryptionAPI and InscryptionCommunityPatch are optional. The renderer retains its compatibility hooks for the 2.24.1 API package. With Community Patch 2.24.2, it uses the upstream Disk fixes and reads display costs for Gravestone and Canvas through `GetDisplayCosts` when available.

- Inspired by divisionbyz0rro's [Original Card Renderer](https://github.com/divisionbyz0rro/Infiniscryption/tree/main/DefaultRenderers), with automatic temple-based model selection, reusable model branches on each card, and native wizard portrait slots.

## Scope

The renderer targets Act 1, Act 3, and the Grimora and Magnificus finale scenes. Act 2's pixel rendering is outside this project's scope. Giant prefab variants are currently selected only for `PlayableCard` types.

## 0.3.2

- Face player-side Wizard slot stats and ability icons toward the player on non-Magnificus boards.
- Update Wizard slot icons as cards gain, lose, or hide abilities in battle.
- Use ability textures when 3D meshes are missing and skip icons with neither asset.

## 0.3.1

- Routes card models, render cameras, and auxiliary icons by the card's temple.
- Synchronizes Wizard slot portraits and improves the display of optional API custom costs across 3D models.
- Detaches camera targets before releasing scene snapshot textures and skips legacy Disk compatibility patches on Community Patch 2.24.2.
