# Claude Mario Clone

A Mario-style 2D platformer built in Unity with Claude Code.

## Build & Run

- Open project in **Unity 6 (6000.4.0f1)** — this is the confirmed working version
- Press **Play** in the Unity Editor to run
- No build step required for development

## MCP Server

Start before every Claude Code session:
1. **Window → MCP for Unity → Start Server** (runs on `localhost:8080`)
2. Claude Code connects automatically via `.mcp.json`
3. Verify with `telemetry_ping` — confirmed working as of 2026-03-30

## Packages

- **TextMeshPro** is bundled in `com.unity.ugui` (v2.0.0) in Unity 6 — do **not** try to install `com.unity.textmeshpro` separately, it is not compatible with Unity 6000.x

## Project Structure

```
Assets/
  Scripts/
    Player/       - PlayerController
    Enemies/      - Enemy base class
    World/        - CameraFollow, GoalFlag
    Collectibles/ - Coin
    UI/           - GameManager, UIManager
  Prefabs/        - Reusable game objects
  Sprites/        - 2D art assets
  Tilemaps/       - Tile palette assets
  Audio/          - Sound effects and music
```

## Architecture

- **GameManager** — singleton, owns score/lives/coins, handles respawn and level transitions
- **UIManager** — singleton, updates HUD text
- **PlayerController** — physics-based movement using Rigidbody2D; uses legacy Input system (`Input.GetAxisRaw`)
- **Enemy** — patrols, reverses at walls/ledges, dies when stomped
- **Coin** — trigger-based collectible, reports to GameManager

## Tags & Layers Required in Unity

Set these up in Unity before running:
- **Tags:** `Player`, `DeathZone`
- **Layers:** `Ground`, `Wall` (used for physics raycasts in PlayerController and Enemy)

## Code Style

- Use `[SerializeField]` for inspector-exposed fields, not `public`
- One script per file, filename matches class name
- Keep MonoBehaviours thin — logic in methods, not Update()
- No coroutines for simple delays — use `Invoke()`

## Scene Setup Checklist

When building a new scene:
- [ ] Add **GameManager** GameObject with GameManager.cs
- [ ] Add **UIManager** GameObject with UIManager.cs + Canvas
- [ ] Add **Main Camera** with CameraFollow.cs, target set to Player
- [ ] Set Player tag to `Player`
- [ ] Add a death zone trigger below the level tagged `DeathZone`
- [ ] Set ground and wall tilemaps to correct physics layers
