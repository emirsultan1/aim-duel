# Game Design Doc — Aim Duel

## Pitch
1v1, aim only. No abilities, no economy, no loot. Whoever aims better wins.

## Core loop
1. Pick settings (HP pool, weapon, opponent: bot or friend)
2. Spawn on opposite sides of a circular Roman arena
3. Fight until one player hits 0 HP
4. Results screen (accuracy, damage, time to kill) → rematch

## Match settings
| Setting  | Options                        | Default |
|----------|--------------------------------|---------|
| HP       | 2000 / 4000 / 8000 / 10000     | 4000    |
| Weapon   | Laser / Revolver / AR          | Laser   |
| Opponent | Bot / Friend                   | Bot     |
| Rounds   | Bo1 / Bo3 / Bo5                | Bo3     |

## Weapons (first-pass numbers — tune in playtesting)
| Weapon   | Mode      | Damage            | Rate            | Notes                        |
|----------|-----------|-------------------|-----------------|------------------------------|
| Laser    | Beam      | 200 per second on target | continuous | Pure tracking, hitscan       |
| Revolver | Semi-auto | 250 body / 500 head | 1 shot / 0.6s | Pure clicking, no spread     |
| AR       | Full-auto | 30 body / 60 head | 10 shots / s    | Small spread, light recoil   |

All weapons are hitscan. No reloads in v1 (aim only).

## Movement
- WASD strafe, jump, crouch
- Speed tuned so tracking is hard but fair (start ~6 m/s)
- No sprint, no slide in v1

## Bot
- Random strafing: picks a direction + duration (0.2–1.2 s), occasional jumps/crouches
- Difficulty = movement speed + change frequency
- v1: bot doesn't shoot (target dummy). v2: bot shoots with reaction delay + aim error

## Arena
- Circular colosseum floor, ~40 m diameter
- A few pillars for cover (toggleable: "open arena" mode for pure aim)
- Low-poly / asset-store look first, polish later

## Out of scope for v1
Ranked, cosmetics, anti-cheat servers, replays.
