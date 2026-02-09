# RetroGame - MonoGame Retro-Style Video Game

## Project Overview
A retro-style 2D action game built with MonoGame (C# / .NET 9.0). The game features pixel art graphics, chiptune-style audio, and classic arcade gameplay mechanics.

## Tech Stack
- **Framework**: MonoGame 3.8 (DesktopGL - cross-platform)
- **Language**: C# / .NET 9.0
- **Content Pipeline**: MonoGame Content Builder (MGCB)

## Project Structure
```
RetroGame/
├── Content/           # Game assets (sprites, audio, fonts) managed by MGCB
├── Engine/            # Core engine systems (input, audio, scene management)
├── Entities/          # Game entities (player, enemies, projectiles)
├── Scenes/            # Game scenes/screens (menu, gameplay, game over)
├── Components/        # ECS-style components (transform, sprite, collider)
├── Systems/           # Game systems (physics, collision, rendering)
├── Utils/             # Utility classes (sprite sheets, animation, math helpers)
├── Game1.cs           # Main game class
├── Program.cs         # Entry point
└── RetroGame.csproj   # Project file
```

## Build & Run
```bash
dotnet build
dotnet run
```

## Content Pipeline
Assets go in the `Content/` directory and are managed via `Content/Content.mgcb`.
Use the MGCB Editor or edit the .mgcb file directly:
```bash
dotnet mgcb-editor Content/Content.mgcb
```

## Coding Conventions
- Use file-scoped namespaces (`namespace RetroGame;`)
- Use C# 12 features (primary constructors, collection expressions, etc.)
- Keep classes focused - one responsibility per class
- Use `readonly` and `const` wherever possible
- Prefix private fields with underscore (`_fieldName`)
- Target 320x180 internal resolution scaled up for retro pixel-perfect look
- Use 16x16 pixel tile size as the base unit
- All game logic in Update(), all rendering in Draw() - never mix them

## Game Design Target
- **Genre**: Retro arcade action (think Galaga / Space Invaders meets roguelite)
- **Resolution**: 320x180 internal, scaled to window size with pixel-perfect rendering
- **Art Style**: Pixel art, limited color palette (NES-inspired)
- **Audio**: Chiptune style
- **Controls**: Keyboard (WASD + Space/Enter) and gamepad support

## PR Requirements
- Use conventional commit format: `feat:`, `fix:`, `refactor:`, `docs:`, `test:`, `chore:`
- PRs must build successfully (`dotnet build` with no errors)
- Keep PRs focused on a single story
