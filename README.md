# 3DRenderer

Bring a mixed deck to Leshy’s table and you can tell which temple each card comes from at a glance. Nature cards are printed on paper, Undead cards are carved into gravestones, Tech cards appear on disks, and Wizard cards use Magnificus’s painted canvases. In battle, wizards with a 3D portrait also appear above their slots.

## What shows up on the table?

- **Card choices and battles.** The model follows the card’s temple wherever you see it in a supported 3D scene. Giant playable cards use their giant model where one is available.
- **Upgrades from other temples.** A gravestone or disk can display the sigil it gained from a merge or a totem. In battle, non-Tech cards can show a shield or a latch when gameplay grants them.
- **Wizard combat.** Slot stats and sigils follow the battle portrait. Orange Mage casts from the gem in its left hand, and Blue Mage fires from its right.

## Where it works

Play in Act 1, Act 3, or the Grimora and Magnificus finale scenes. Act 2 keeps its pixel art. InscryptionAPI and InscryptionCommunityPatch are optional. When available, their display-cost support lets gravestones and canvases show custom costs.

## About the project

3DRenderer is an AI-generated mod. It uses Inscryption’s own card models and takes inspiration from divisionbyz0rro’s [Original Card Renderer](https://github.com/divisionbyz0rro/Infiniscryption/tree/main/DefaultRenderers).

## 0.3.3

- Rotate player-side Wizard stats and ability icons around the slot center on non-Magnificus boards.
- Align merge and totem icons with the Gravestone card model as it moves.
- Improve cost, gem, and ability-icon rendering with optional InscryptionAPI and Community Patch installations.

## 0.3.2

- Face player-side Wizard slot stats and ability icons toward the player on non-Magnificus boards.
- Update Wizard slot icons as cards gain, lose, or hide abilities in battle.
- Use ability textures when 3D meshes are missing and skip icons with neither asset.

## 0.3.1

- Routes card models, render cameras, and auxiliary icons by the card's temple.
- Synchronizes Wizard slot portraits and improves the display of optional API custom costs across 3D models.
- Detaches camera targets before releasing scene snapshot textures and skips legacy Disk compatibility patches on Community Patch 2.24.2.
