# Virelith Foundation

## Purpose

Virelith should grow through systems, not piles of isolated items.

A new item, enemy, tile, or biome should usually answer four questions before it enters the mod:

1. What fantasy does it serve?
2. What progression step does it unlock?
3. What mechanic teaches or deepens the mod identity?
4. What code system can future content reuse from it?

## Core Pillars

- Echo: enemies, weapons, and biomes can remember actions and react later.
- Living materials: early content should feel grown, shaped, or awakened instead of simply crafted.
- Hollow pressure: deeper content should make the world feel like something is answering the player.
- Class identity: Virelith can add new playstyles, but each one needs clear rules and readable balance.

## First Technical Foundations

- VirelithRogueDamageClass: base for thrown dagger/rogue-like weapons.
- VirelithBalance: shared constants for damage, use time, speed, and hitbox tuning.
- Chapter documents: each chapter gets a short plan before it gets many files.

## Content Rules

Avoid filler items. A new item should do at least one of these:

- Create a behavior Terraria does not already cover well.
- Teach a mechanic that will matter later.
- Fill a real progression gap.
- Open a new build path for the player.
- Support exploration, crafting, or world interaction instead of only combat.

## Near Roadmap

1. Finish Chapter 01: Living Bark.
2. Build the Virelith Rogue path from Root Dagger into 2 or 3 early weapons.
3. Add one Living Bark utility item with a unique non-combat purpose.
4. Add one small world feature that hints at future Hollow content.
5. Create the first reusable enemy AI helper after Ink Zombie behavior stabilizes.

## Learning Notes

When adding code, prefer small named methods.

Good:

- FindTarget()
- HandleObstacle()
- ApplyGroundMovement()
- MarkTarget()

This makes the code easier to read because each method explains one idea. Big mods stay possible when each file stays understandable.
