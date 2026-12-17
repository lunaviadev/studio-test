# Ability Prototype — Studio Test A: Gameplay Programmer

**▶ Windows build: **▶ Windows build: [Download V1.0](https://github.com/lunaviadev/studio-test/releases/tag/V1.0)****

A top-down greybox combat prototype (Unity 6 URP) with a snappy player controller, two
data-driven abilities with live-tunable variants, and an enemy that telegraphs its attacks.
Everything a designer would tune lives in ScriptableObject assets: no code changes needed.

![Arena](Docs/arena.jpg)

**Combat:** Bolts (projectile) and Slash (melee) with hit-stop, hit flash, knockback and
camera shake; the HUD shows each cooldown.

![Combat](Docs/combat.gif)

**Enemy telegraph:** the orange ring grows during the wind-up; if you're inside it when it
lands, the slam hits with heavy hit-stop, shake and knockback.

![Enemy telegraph](Docs/enemy-telegraph.gif)

---

## How to run

**Build:** download the release zip, extract, run `AbilityPrototype.exe`.

**Editor:** open the project in **Unity 6000.0.50f1**, open `Assets/_Project/Scenes/Arena.unity`, press Play.

## Controls

| Action | Keyboard & Mouse | Gamepad |
|---|---|---|
| Move | WASD / Arrow keys | Left stick |
| Aim | Mouse | Right stick (falls back to move direction) |
| Ability 1 (Slash) | Left mouse | X / Right bumper |
| Ability 2 (Bolt) | Right mouse | Right trigger / Y |
| Dash (i-frames) | Space / Left Shift | A / Left trigger |
| Restart | R | Start |

The last-used aim device wins automatically, so you can switch between mouse and pad mid-game.

## Task status

| Task | Status | Notes |
|---|---|---|
| 1. Player controller | **Done** | Input System, KB/M + gamepad, fixed top-down camera, dash with i-frames |
| 2. Two abilities | **Done** | Melee arc + projectile; cooldowns; values in data assets; extra variants made with no code (Slam, Spread) |
| 3. Enemy & feedback | **Done** | Shared `Health` component, death handling, **four** game-feel touches: hit-stop, camera shake, knockback, hit flash |

---

## How to add a new ability (for designers)

You never need to open code to make a new ability **variant**.

1. In the Project window go to `Assets/_Project/Data/Abilities/`.
2. **Duplicate** (Ctrl+D) the asset closest to what you want, e.g. `Projectile_Bolt`,
   or right-click → **Create → Prototype → Abilities → Melee / Projectile** for a blank one.
3. Rename it (e.g. `Projectile_Sniper`) and change its values in the Inspector:
   - **Presentation**: name and HUD colour.
   - **Timing**: cooldown in seconds.
   - **Hit / Projectile**: damage, range, knockback; for projectiles, speed, radius,
     **count** and **spread** (count 5 + spread 50° = shotgun).
   - **Feel**: `Hit Stop Seconds` (impact freeze) and `Camera Shake` (0–1).
     Bigger hits should freeze longer and shake harder.
4. Select **Player** in the `Arena` scene, find **Ability Caster → Slots**, and drag your
   asset into slot 0 (Ability 1 button) or slot 1 (Ability 2 button).
5. Press Play. You can keep tweaking values **during Play Mode**: changes apply on the next cast.

Examples already in the project:

| Asset | Type | What makes it different |
|---|---|---|
| `Melee_Slash` | Melee | 130° arc, fast 0.35 s cooldown |
| `Melee_Slam` | Melee | 360° arc, big knockback, long hit-stop, 1.6 s cooldown |
| `Projectile_Bolt` | Projectile | single fast shot |
| `Projectile_Spread` | Projectile | 5 shots in a 50° fan, shorter range |

Enemies work the same way: duplicate `Assets/_Project/Data/Enemies/Enemy_Grunt`, tune it,
and add it to **Enemy Spawner → Definitions**. Player movement and dash values live in
`Assets/_Project/Data/PlayerMovementSettings`.

*A new ability **type** (a beam, a trap) is the one case that needs code: a new subclass of
`AbilityDefinition` with an `Activate` method, about 40 lines. See `MeleeAbility.cs`.*

---

## Architecture

```
PlayerInputReader ──events──► PlayerMotor   (movement, knockback)
                          ├─► PlayerAim     (facing)
                          ├─► PlayerDash    ──CooldownStarted──► HUD
                          └─► AbilityCaster ──CooldownStarted──► HUD
                                   │ Activate(context)
                                   ▼
                        AbilityDefinition (ScriptableObject)
                         ├─ MeleeAbility       ┐ TryApplyDamage(DamageInfo)
                         └─ ProjectileAbility  ┘
                                   ▼
Health ──Changed / Damaged / Died──► HitFlash, PlayerMotor / EnemyController knockback, HUD, DespawnOnDeath
   └── static AnyDamaged ──► GameFeelDirector ──► HitStop, CameraShake
```

Key decisions:

- **No god script.** The player is six small components, each with one job. Only
  `PlayerInputReader` touches the Input System.
- **Abilities use the strategy pattern via ScriptableObjects.** I chose this over a big
  enum + switch because a new variant is then just a new asset, and a new type is one new
  class with no edits to existing code. Assets are stateless; cooldowns live on the caster,
  so one asset can be shared by many characters.
- **Events for health and cooldowns.** `Health` knows nothing about UI or effects. The HUD
  listens for `CooldownStarted` and animates locally, so it doesn't poll every frame.
- **Hit feel is data, playback is global.** Each attack carries a `HitFeel` (hit-stop and
  shake) in its asset. `GameFeelDirector` listens to `Health.AnyDamaged` and plays it, so
  abilities never reference the camera.
- **Feel choices:** separate acceleration and deceleration (decel higher: no drift), instant
  rotation to aim, a 0.12 s **input buffer** on abilities so presses just before a cooldown
  ends aren't eaten, and dash direction carried into the run.
- **Enemy: a small enum FSM** (Chase → WindUp → Recover, Stagger on hit). With four states a
  behaviour tree would be over-engineering. Each state is one short method, not a giant
  if/else. The slam is **telegraphed** by a growing orange ring; dashing out avoids it.
- **Projectiles sphere-cast** along their path each frame instead of using Rigidbodies, so
  fast shots can't tunnel through enemies.
- **The scene is built from code** (`Tools → Prototype → Rebuild Arena Scene`,
  `PrototypeSceneBuilder.cs`, editor-only). This makes the setup reproducible and reviewable
  as text. It only creates data assets if they're missing, so re-running keeps tuning.

## Running the tests

**In the editor:** Window → General → **Test Runner** → run **EditMode** and **PlayMode**.

**From the command line:**

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.0.50f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results-editmode.xml
```

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.0.50f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults results-playmode.xml
```

- **EditMode (9):** `Health` damage, friendly fire, i-frames, single death event, heal
  clamping; `Cooldown` timing and live duration changes.
- **PlayMode (5):** loads the real Arena scene. It checks that enemies spawn on the NavMesh and
  close in, that both abilities cast and go on cooldown, that a projectile damages an enemy, and
  that the death panel shows. Any error logged during a test fails it, which doubles as a
  "no console errors" check.

## Making the Windows build

`Tools → Prototype → Build Windows 64-bit` (outputs to `Builds/Windows/`, which is git-ignored).
When zipping for release, leave out the `*_BurstDebugInformation_DoNotShip` folder.

## Known issues

- **No object pooling** for projectiles and swing visuals (Instantiate/Destroy). Fine at this
  scale (a handful per second). A pool would be the first optimisation if counts grew.
- **Hit-stop resets `Time.timeScale` to 1** when it ends. That would conflict with a pause menu
  (there isn't one); a real game would route time scale through one owner.
- **The Brute's bigger size is visual only**: its collider and NavMesh radius match the Grunt's.
- **Melee has no line-of-sight check**, so a swing can hit through a low wall.
- Greybox only: no animation, audio or VFX beyond the slash fan, projectile trail and
  telegraph ring.

## Hours spent

7 hours on Wednesday December 16th. 
2 hours on Thursday December 17th.

## Post-mortem

**Final metrics**

- Tasks: 3 of 3 done (controller, two data-driven abilities, enemy and feedback)
- 4 ability variants (Slash, Slam, Bolt, Spread) and 2 enemy variants (Grunt, Brute), all made from data assets
- 4 game-feel touches (the brief asked for 2): hit-stop, camera shake, knockback, hit flash
- 28 runtime scripts, none longer than about 200 lines, plus 3 editor-only scripts
- 14 automated tests passing (9 EditMode, 5 PlayMode)
- Windows build: 93 MB, no console errors
- Frame rate: [60]
- Hours spent: 9
- Commits: [1]

**What went well**

In terms of what went well, I feel like this entire project was something I'm incredibly comfortable with doing. Having worked in unity for a long while now, making basic character controllers and abilities is something I've done hundreds of times but is always a good refresher to keep on top of. I think the combat for the most part feels smooth and responsive, no floaty behaviour and actions happen rapidly. It's not the most fun but also wasnt intended to be due to it being a bit of a rush job.

**What went wrong**

In terms of what went wrong I got quite a few errors during the prototyping stages which caused me a decent bit of frustration due to the time pressure. Naturally this led me to resort to using Claude Code in order to assist with bug fixing becuase I wanted to finish and have it over and done with. Usually I prefer to do all my work myself but due to the time pressure and just needing to hav eit finished by thursday afternoon so I could go home I ended up using AI to help speed things up which I probably wouldn't do in hindsight because its not a perfect reflection of my ability. 

**What I'd do differently**

The task outline mentions committing in smaller steps and this is definitely probably my achillies heel in terms of I have a really bad habit of basically never pushing changes and I do this on a lot of projects, I can often go days or even weeks forgetting to push because if I am mostly working solo on projects I just kinda forget. This is definitely a bad habit because in a worst case scenario if I completely ruined the project at some point and didnt have the time to fix it, I wouldn't have a previous version to revert back to and work from, effectively killing all my work and having to start from scratch!

Also I think I probably should've picked a different task which maybe would've pushed me more out of my comfort zone since ability programming is something I've done a lot so I kinda just settled into doing something I'm familiar with since I knew I could do it well and quickly. Though maybe attempting to push myself a little with what I did with it also could've been the move. 

## AI usage

See [AI_DECLARATION.md](AI_DECLARATION.md).
