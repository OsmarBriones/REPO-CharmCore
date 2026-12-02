# Changelog

## [1.0.0] - 2026-12-01

### Added
- Powers from your pockets: a Charm mod ties a power to a valuable, active while that valuable is stored in a [Pockets](https://thunderstore.io/c/repo/p/OsmarBriones/Pockets/) slot.
- Wear: using a power wears its valuable down, and a worn-out valuable breaks.
- The inventory slot shows when a power is cooling down or charging.
- Hold a charm's valuable to read what it does (turn it off with `ShowDescriptions`).
- The host's settings apply to everyone: `Enabled`, `WearMultiplier` and each charm's own settings.
- `DebugMode` and `SpawnNow` for every charm, to test a power without searching for its valuable.
- For mod authors: the `Charm` and `CharmsApi` API (cooldowns, wear, charging, damage and wear hooks, requests to the host, on-screen descriptions).
