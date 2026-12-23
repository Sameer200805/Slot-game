# Unity Slot Game

## Game Overview
A slot machine with one payline. Each spin costs a fixed bet. You win when every reel shows the same symbol; each symbol has its own payout multiplier.

## Run the WebGL Build
1. `cd Build/WebGL`
2. `python -m http.server 8000`
3. Open http://localhost:8000

Opening `index.html` directly from disk will not work.

## Bonus Features
- Selectable bet: 10, 50 or 100.
- Clickable lever with a pull animation.
- Restart prompt when credits run out.
- Spin and win sound effects.

## Payouts
| Line | Chance per reel | Pays |
|---|---|---|
| 3 Cherry | 40% | 5x bet |
| 3 Bell | 30% | 10x bet |
| 3 BAR | 20% | 30x bet |
| 3 Seven (jackpot) | 10% | 100x bet |

Theoretical return to player is 93.0%.

## Thought Process and Approach
- **Rules apart from visuals.** `SlotMachine` runs the round, `PayoutEvaluator` decides wins and `Wallet` holds credits. `SlotView` only displays state and forwards button clicks.
- **Outcome first, animation second.** Each result is picked before its reel moves, so frame rate and easing cannot change it.
- **Weighted, unbiased randomness.** `SlotRandom` uses a cryptographic generator with rejection sampling to avoid modulo bias.
- **Data-driven symbols.** Sprite, weight and payout live in `ScriptableObject` assets, so tuning needs no code change.
- **Reproducible scene.** An editor script builds the scene, reel prefab and symbol assets from the art in `Assets/UI`.

## Open From Source
Requires Unity 2022.2 or newer. Open the project, then open `Assets/Scenes/Main.unity` and press Play. To rebuild, use the **Slot Game** menu: **1. Build Scene**, then **2. Build WebGL**.
