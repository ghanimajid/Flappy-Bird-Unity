# Flappy Bird — Unity

A fully functional Flappy Bird clone developed in Unity as part of my game development learning journey. This project covers core 2D game development concepts including physics, UI, audio, and game state management.

---

## Demo

> *Coming soon — build will be uploaded to itch.io*

---

## Features

| Feature | Description |
|---|---|
| Bird Movement | Gravity-based physics with tap-to-flap input |
| Pipe System | Randomized pipe spawning with object pooling |
| Collision Detection | Precise 2D collider-based hit detection |
| Score System | Real-time score tracking with persistent best score |
| Game States | Start, playing, and game over state management |
| UI | Clean HUD with score display and game over screen |
| Audio | Sound effects for flap, score, and death |
| Camera Shake | Juice effect on collision |

---

## Built With

- **Engine** — Unity 6.3 LTS (6000.3.21f1)
- **Language** — C#
- **Physics** — Unity 2D Physics (Rigidbody2D)
- **UI** — TextMesh Pro
- **Input** — Unity Input System
- **Version Control** — Git & GitHub

---

## Project Structure

```
Assets/
├── Scripts/        # All C# game logic
├── Prefabs/        # Reusable GameObjects (pipes)
├── Scenes/         # Game scenes
├── Sprites/        # 2D art assets
├── Audio/          # Sound effects
└── Settings/       # Render pipeline and input settings
```

---

## Key Concepts Practiced

- **MonoBehaviour lifecycle** — Start, Update, FixedUpdate
- **Prefabs & Instantiation** — Dynamic pipe spawning
- **Object Pooling** — Performance-efficient pipe recycling
- **Rigidbody2D & Colliders** — Physics-based movement and collision
- **ScriptableObjects / PlayerPrefs** — Persistent best score
- **Animator & Animation Clips** — Bird flap animation
- **AudioSource** — In-game sound effects
- **Git workflow** — Commits, branches, and version control

---

## Getting Started

### Prerequisites
- Unity 6.3 LTS or higher
- Git

### Installation

```bash
git clone https://github.com/ghanimajid/Flappy-Bird.git
```

Open the project in Unity Hub → Open → select the cloned folder.

Press **Play** in the Unity Editor to run the game.

---

## Roadmap

- [ ] Mobile Android build
- [ ] Publish on itch.io
- [ ] Add difficulty scaling
- [ ] Add parallax scrolling background

---

## About

This is one of my first Unity projects, built as part of a structured game development learning path. I followed a tutorial for the initial structure, then extended and studied the codebase to understand how each system works.
