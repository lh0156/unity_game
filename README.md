# Pop Rush Unity Prototype

This folder contains a playable Unity prototype for a "no-brain, quick fun" mobile puzzle loop:

- one-hand tap gameplay
- short-session score chasing
- stage progression with timer pressure
- soft/hard currency (coin, gem)
- continue flow (gem or ad stub)
- shuffle booster with coin sink

## How to run

### Option A (recommended): one command setup

```bash
/Users/developseop/Desktop/life/unity-pop-rush-prototype/setup_project.sh /absolute/path/to/YourUnityProject
```

Then open the Unity project and press Play. `GameRoot` is auto-created at runtime.

### Option B: manual copy

1. Create a new Unity 2D project (Unity 2022.3 LTS or newer).
2. Copy `unity-pop-rush-prototype/Assets/Scripts` into your Unity project's `Assets/Scripts`.
3. Press Play.

Everything (game root, board, camera, HUD, buttons, overlay) is created at runtime.

## Prototype notes

- "Ad continue" is implemented as a stub button (no ad SDK integration yet).
- Currency is stored with `PlayerPrefs`.
- This is intentionally code-first for fast iteration; swap to prefabs and polished VFX once the loop feels good.

## Product docs

- Product policy (KO): `PRODUCT_POLICY_KO.md`
- Product manual (KO): `PRODUCT_MANUAL_KO.md`
- Policy QA test cases (KO): `QA_POLICY_TC_KO.md`
- Policy QA runner: `qa/run_policy_qa.sh`
