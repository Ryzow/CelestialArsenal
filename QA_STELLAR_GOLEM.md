# Stellar Golem – QA / Change Notes

## Implemented
- No living player remains: boss enters `StateDespawn`, becomes invulnerable and non-damaging, plays a 60-tick core-collapse dissolve, then deactivates without loot or downed-boss progression.
- Multiplayer targeting now selects the nearest active, living player; if another player is still alive, the encounter continues against that player.
- Boss map/head icon is registered through `[AutoloadBossHead]` and `BossHeadTexture`, and the texture filename is `StellarGolem_BossHead.png`.
- Added Meteor Rain in both phases and Star Nova in phase 2. Both reuse the existing shard/orb projectile textures.
- Attack rotation remains chained without a long idle cooldown; each attack retains a short telegraph/recovery window for fairness.

## Static checks
- C# braces and parentheses are balanced.
- Boss head texture references match the renamed file.
- New AI states are included in the main AI switch.
- ZIP contents include the full mod folder.

## Not verified
- A tModLoader build and in-game multiplayer test could not be run in this environment because the .NET/tModLoader build toolchain is unavailable. Please test single-player and host/client multiplayer before publishing.


## Daybreak Enrage Update
- Starforged Beacon remains night-only; the Stellar Golem does not despawn when sunrise begins.
- At sunrise, Daybreak Enrage activates and ramps over the daytime (up to 1.75x contact/projectile damage, +18 defense, and 1.35x movement/projectile speed).
- Attack cadence becomes faster as the day progresses. The enrage state/timer is synchronized through NPC extra AI in multiplayer.
- Phase 2 continues to use its existing independent `NPC.ai[2]` flag and attack pool; daybreak enrage does not overwrite phase state.
- Still requires in-game verification: test sunrise during both phases, server/client synchronization, and confirm phase 2 transition/attacks after sunrise.
