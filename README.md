# MLCars

Self-driving cars that learn to follow an endless, procedurally generated checkpoint track using **Unity ML-Agents** and **PPO** reinforcement learning.

<p align="center">
  <img src="docs/images/driving.gif" alt="Cars driving through checkpoints, isometric follow camera" width="720">
</p>

<p align="center">
  <img src="docs/images/overview.gif" alt="Top-down view of the generated track" width="360">
  <img src="docs/images/chase.png" alt="Chase view of the leading car approaching the green target checkpoint" width="440">
</p>

> **Note:** The clips show the included model `Assets/Models/MLCar.onnx`. It was trained for only about 2 minutes (500k steps, mean reward rising from about 0 to 25), so the cars still wander. Train longer for clean racing lines.

## Features

- **Endless procedural track.** Checkpoints spawn ahead of the leading car at random distances and turn angles.
- **16 ghost cars.** Cars train side by side on the same track. Collisions between cars are disabled on the `Car` layer, and each car gets a random paint color.
- **Leader highlighting.** The leader's current target checkpoint glows **green**, the next one glows **yellow**, and all others stay translucent white.
- **Isometric follow camera.** The camera smoothly tracks whichever car is furthest along.
- **Manual driving.** Use the heuristic mode to drive with WASD or the arrow keys and test the car physics.

<p align="center">
  <img src="docs/images/pack.png" alt="Low-poly cars in random colors following each other" width="49%">
  <img src="docs/images/isometric.png" alt="Isometric game view with glowing target checkpoints" width="49%">
</p>

## How it works

### Agent (`CarAgent`)

| | |
|---|---|
| **Actions** (continuous, 2) | `[0]` throttle / reverse (-1..1), `[1]` steering left / right (-1..1) |
| **Observations** | position, rotation, linear and angular velocity, current and next checkpoint in the car's local space |
| **Decision period** | 5 |

### Rewards

| Event | Reward |
|---|---|
| Speed toward the current checkpoint | `+0.001 × forward speed` per step |
| Reaching the correct checkpoint | `+1.0` (resets the timer) |
| No checkpoint within 10 s | `-1.0`, episode ends |
| Falling below `y = -5` | `-1.0`, episode ends |

### Track (`TrackManager`)

- Spawns `initialCount` (15) checkpoints at start.
- Each new checkpoint is 10–18 units from the previous one and turns at most ±45°.
- Keeps `lookaheadBuffer` (8) checkpoints ahead of the leading car.
- Tracks the leader and recolors checkpoints when the leader changes.

## Project structure

```
Assets/
  Scripts/
    CarAgent.cs       # ML-Agents agent: physics controls, observations, rewards
    CarPaint.cs       # random paint color per car
    TrackManager.cs   # procedural checkpoint spawning, leader tracking, colors
    Checkpoint.cs     # trigger that notifies the car that reached it; color and glow
    CameraFollow.cs   # isometric camera following the leading car
  Materials/          # car paint, glass, tires, lights, ground, checkpoint
  Models/MLCar.onnx   # trained policy (quick 500k-step run)
  Prefabs/            # Car (low-poly model), Checkpoint
  Textures/           # ground grid
  Scenes/SampleScene.unity
config/
  car_config.yaml     # PPO hyperparameters
```

## Requirements

- Unity **6000.5.4f1** (URP)
- `com.unity.ml-agents` **4.2.0**
- Python **3.10** with `mlagents` **1.1.0** for training

## Getting started

1. Open the project in Unity and load `Assets/Scenes/SampleScene.unity`.
2. Press **Play**. With no trainer connected, the cars run the included model `Assets/Models/MLCar.onnx`.
3. To drive yourself, set the Car prefab's **Behavior Parameters → Behavior Type** to **Heuristic Only** and use **WASD** / **arrow keys**.

## Training

Set up the trainer once (uses [uv](https://docs.astral.sh/uv/)):

```bash
uv venv --python 3.10 .venv
echo "grpcio>=1.60" > overrides.txt
uv pip install --python .venv/bin/python --override overrides.txt mlagents==1.1.0 "setuptools<70" torch==2.2.1
```

On Apple Silicon, `mlagents` 1.1.0 pins `grpcio<=1.48.2`. That version has no arm64 wheel and fails to compile, so the override installs a newer `grpcio`. `setuptools<70` provides `pkg_resources`, which `mlagents` still imports.

Start the trainer from the project root, then press **Play** in Unity when prompted:

```bash
.venv/bin/mlagents-learn config/car_config.yaml --run-id=car_run_01
```

For faster training, build the scene as a macOS player into `Build/` and run several headless environments:

```bash
.venv/bin/mlagents-learn config/car_config.yaml --env=Build/Train/MLCars.app --num-envs=4 --no-graphics --run-id=car_run_01
```

Watch progress in TensorBoard:

```bash
.venv/bin/tensorboard --logdir results
```

The PPO setup (`config/car_config.yaml`, behavior name `ML Car`):

| Parameter | Value |
|---|---|
| batch / buffer size | 128 / 2048 |
| learning rate | 3e-4 (linear decay) |
| network | 2 × 128 hidden units, normalized inputs |
| gamma / lambda | 0.99 / 0.95 |
| time horizon | 64 |
| max steps | 10M |

When training finishes, copy `results/<run-id>/ML Car.onnx` to `Assets/Models/MLCar.onnx` (or assign it to the Car prefab's **Behavior Parameters → Model**).
