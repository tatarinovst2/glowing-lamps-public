# Glowing Lamps (Unity Indie Project – Code Showcase)

![Screenshot](screenshot.png)

To view the Steam game page, open [Steam Link](https://store.steampowered.com/app/3652160/Glowing_Lamps/).

## Overview

This repository contains selected source code and systems developed for a 2D Unity indie game project.
The focus of this codebase is to showcase programming structure, gameplay systems,
and engineering approach rather than provide a fully buildable project.

## Project Summary

*Glowing Lamps* is a stealth-action sandbox game set in an alternate 1990s environment.
The gameplay emphasizes player choice, allowing multiple approaches to problem-solving such as stealth,
direct combat, or dialogue-driven progression.

## Role & Responsibilities

This project was developed as an indie Unity project. Key responsibilities included:

- Gameplay systems programming in Unity (C#)
- Core player controller and interaction systems
- AI behavior logic and NPC response systems
- Game state flow (menu → gameplay → fail/success loops)
- Iterative development and performance considerations
- Integration of dialogues and animations

## Custom Framework (2DKit)

Can be found under ``Assets/Plugins/2DKit``.
It is a custom framework developed in parallel with the game as a reusable internal "plugin" layer.
The goal was to create a consistent base architecture that could be reused across multiple indie projects.

The framework includes core systems for:

- Save / load architecture with modular `ISaveable` / `IPreSaveable` interfaces
- Input abstraction layer built on top of Unity’s New Input System
- Item/inventory system
- Interaction framework for world objects
- UI feedback systems integrated with gameplay events
- Scripts most commonly used across projects, i.e. trigger handling or camera following
- Custom dialogue system with branching dialogue trees and event callbacks

## Supporting projects

Some projects in Python have been developed to support the game development process, including:
- A dialogue tree visualizer: [Link](https://github.com/tatarinovst2/gl-dialogue-visualizer)
- Pixel art animation generation tool based on UV mapping similar to
[Astortion](https://www.youtube.com/watch?v=HsOKwUwL1bE): [Link](https://github.com/tatarinovst2/uv_mapping_for_pixel_art)

## Technologies

### Custom Systems

- Reusable gameplay framework (2DKit)
- Save/load architecture
- Dialogue system
- Item & inventory system
- Event-driven gameplay architecture
- Graph-based pathfinding

### Dependencies

- Unity 2022.3 LTS
- C# (.NET / MonoBehaviour architecture)
- Unity Input System package
- TextMesh Pro 3.0.9
- NaughtyAttributes
- SmartLighting2D (paid plugin by FunkyCode)
