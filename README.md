# Aim Duel (working title)

A free 1v1 aim duel game for PC (Steam). Two players in a Roman-style arena, nothing but raw aim.

- **Selectable HP:** 2K / 4K / 8K / 10K
- **Weapons:** Laser beam (tracking), Revolver (clicking), AR (spray control)
- **Bot mode:** practise against a bot that strafes randomly when nobody is online
- **Online:** Steam friend invites (P2P), matchmaking later

## Tech
- Unity 6 LTS (C#), URP
- Steamworks via Facepunch.Steamworks or Steamworks.NET (decided at Milestone 3)
- Git + Git LFS

## Repo layout
```
Assets/_Project/Scripts/
  Core/      MatchSettings, Health
  Weapons/   WeaponDefinition, Weapon
  Bot/       BotMovement
docs/        GDD, roadmap, PC setup
```

## Getting started (PC)
See [docs/SETUP_PC.md](docs/SETUP_PC.md).
