# Renegade — Xian Ni-inspired open-world action RPG

An ambitious single-player third-person cultivation action RPG built with Unity 6 LTS and C#.

## Vision
The player begins as a mortal and gradually walks the path of cultivation. Exploration, combat, techniques, artifacts, sect politics, alchemy, and breakthroughs are connected systems.

## Initial target
- Platform: Windows PC
- Camera: third person
- World: open-world, built through streamed regions
- Engine: Unity 6 LTS
- Render pipeline: URP, subject to performance validation
- Input: Unity Input System (planned migration during the first milestone)

## Repository layout
- Assets/Scripts/Player
- Assets/Scripts/Cultivation
- Assets/Scripts/Combat
- Assets/Scripts/Techniques
- Assets/Scripts/World
- Assets/ScriptableObjects
- Assets/Prefabs
- Assets/Scenes
- docs

## Getting started
1. Install Unity Hub.
2. Install Unity 6 LTS and Windows Build Support.
3. Create a 3D URP project named Renegade in this repository directory.
4. Open it in Unity and install the Input System package when prompted.
5. Follow docs/ROADMAP.md.

This is currently a source-first scaffold, not yet a complete playable Unity project. Unity project settings, scenes, packages, assets, prefabs, animations, and generated metadata still need to be created and tested in the Editor.

## IP note
This is a development workspace for a fan project using the requested Xian Ni setting. Renegade Immortal and its characters, names, story, and setting may be protected intellectual property. A public commercial release using those elements would require appropriate authorization. Do not redistribute third-party assets without permission.

## Principles
- Build a small playable vertical slice before scaling the world.
- Keep systems modular and content data-driven.
- Profile early; do not load the entire open world as one scene.
- Do not call a system complete until it has been tested in the Editor and in a build.
