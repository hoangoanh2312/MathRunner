#!/usr/bin/env python3
"""Map 2 V14 standalone STATIC audit; never claims to run Unity Play Mode."""
from pathlib import Path
import hashlib, math, re, struct, sys
ROOT=Path(__file__).resolve().parent
A=ROOT/'Assets'
S=A/'Scripts'
errors=[]
checks=[]
def check(condition, description):
    passed=bool(condition)
    checks.append((passed,description))
    if not passed: errors.append(description)

def text(relative): return (ROOT/relative).read_text(encoding='utf-8')
def sha(relative): return hashlib.sha256((ROOT/relative).read_bytes()).hexdigest()

setup=text('Assets/Scripts/Level02RuntimeSetup.cs')
quiz=text('Assets/Scripts/QuizManager.cs')
slime=text('Assets/Scripts/EnemySlime.cs')
boot=text('Assets/Scripts/MathRunnerBootstrap.cs')
gm=text('Assets/Scripts/GameManager.cs')
hud=text('Assets/Scripts/HUDController.cs')
build=text('ProjectSettings/EditorBuildSettings.asset')
scene2=text('Assets/Scenes/Level02_PirateCave.unity')

# Known SHA-256 hashes of the user's confirmed Map 1 V12 scene/logic.
expected={
 'Assets/Scenes/Level01_PirateIsland.unity':'1072a1f77eb8b371a4dd1bc98f55db1c217cdf929dd648499a2e6ffead86a2a7',
 'Assets/Scenes/Level01_PirateIsland.unity.meta':'33c086a470d4ebbaa86da4f3343e390eeb7d9fab2347903ed8688781fbbd881f',
 'Assets/Scripts/Level01RuntimeSetup.cs':'6c8a30213c6f3bea28b5dbbcc29b2ba31f9b41ac13ece321d107285e7686a979',
 'Assets/Scripts/Level01RuntimeSetup.cs.meta':'224c33ef46339dbfe094160987209c8c886a2b81f22959c017d9b9059206957d',
 'Assets/Scripts/PlayerController.cs':'12fd66b97b0db497d5f10390daae19ce469a2a6d4aa4cbeb77b8b82ee60e0e39',
}
for path, expected_hash in expected.items():
    check((ROOT/path).is_file() and sha(path)==expected_hash,'Map1 V12 unchanged: '+path)
check('Assets/Scenes/Level01_PirateIsland.unity' in build and 'Assets/Scenes/Level02_PirateCave.unity' in build,'Both scenes in build settings')
check('SceneManager.sceneLoaded += HandleSceneLoaded' in boot,'Listener supports Map1 chest -> Map2 scene')
check('systems.AddComponent<Level01RuntimeSetup>()' in boot,'Map1 runtime remains registered')
check('systems.AddComponent<Level02RuntimeSetup>()' in boot,'Map2 runtime registered')
check('SceneManager.LoadScene(nextScene)' in gm and 'Level02_PirateCave' in gm,'Chest goes Map1 -> Map2')
check('CompleteMap2()' in gm and 'ShowMap2Victory' in hud,'Dedicated Map2 victory logic')
check('Time.timeScale = 1f' in boot and 'Time.timeScale = 1f' in gm,'Scene/pause timeScale reset paths')
check('new GameObject("Level02_RuntimeWorld")' in setup,'Map2 creates runtime world')
check('player.AddComponent<PlayerHealth>()' in setup and 'player.AddComponent<PlayerController>()' in setup,'Player health and movement added')
check(setup.find('player.AddComponent<PlayerHealth>()') < setup.find('player.AddComponent<PlayerController>()'),'Health component initialized before controller')
check('controller.moveSpeed = 6f' in setup and 'controller.jumpForce = 10f' in setup and 'body.gravityScale = 3f' in setup,'Map1 movement tuning retained')
check('SetInputEnabled(false)' in setup,'Input disabled on start panel')
check('GameManager.Instance?.ConfigureLevel(coins.Length, actor.transform.position)' in setup,'Map2 scene-local game state setup')
check('save.AddComponent<Checkpoint>()' in setup,'Checkpoint keeps existing save/respawn logic')
check('coin.AddComponent<Coin>()' in setup,'8 coins use original component')
check('EnemySlime slime = enemy.AddComponent<EnemySlime>()' in setup,'Slime component used')
check('slime.ConfigurePatrol(patrolHalfWidths[i],patrolSpeeds[i])' in setup,'Slime Map2-specific tuning applied')
check('chest.AddComponent<Map2FinishChest>()' in setup,'Chest has Map2 finish handler')
check('quiz.difficulty = i+1' in setup,'Quiz trigger numbers 1/2/3 unique')
check('if (cave)' in quiz and 'BuildMediumCaveQuestion(difficulty' in quiz,'Separate cave question bank; Map1 branch unaffected')
check('question = "("+a+" + "+b+") − "+c+" = ?"' in quiz,'Third station includes parentheses two-step question')
check('question = a+" + "+b+" × "+c+" = ?"' in quiz,'Third station includes operations precedence question')
check('new List<int> { correct }' in quiz and 'choices.Contains(choice)' in quiz,'Four unique answer options built')
check('Mathf.Clamp(halfWidth, 0.5f, 3f)' in slime,'Slime patrol setter limits movement')
check('m_Name: Level02_RuntimeWorld' not in scene2,'No duplicated editor/runtime world')
check('collision.enabled = false' in setup and 'GetComponentsInChildren<Collider2D>(true)' in setup,'Art prefabs have no solid colliders')
check('physics.offset = new Vector2(0f,-.32f)' in setup and 'landing.top-.32f' in setup,'Floor collider top matches sprite top')
check('visible.bounds.max.y' in setup and 'floor.bounds.max.y' in setup,'Runtime floor art alignment diagnostic')
check('hit.isTrigger = true; trap.AddComponent<Hazard>()' in setup,'Spikes are damage triggers, not solid ground')

for p in ('PirateCaveBackground.png','CaveSpikes.png'):
    art=A/'Resources/MathRunnerMap2'/p
    check(art.is_file() and (art.with_name(p+'.meta')).is_file(),p+' and .meta exist')
for p in ('PlayerVisual','CoinVisual','SlimeVisual','CheckpointVisual','ChestVisual','TorchVisual'):
    prefab=A/'Resources/MathRunnerMap2'/f'{p}.prefab'
    check(prefab.is_file() and prefab.with_name(prefab.name+'.meta').is_file(),p+' prefab and .meta exist')
for n in ('StationStoneCrystal','StoneWalkwayTile','WoodDeckTile'):
    check((A/'Resources/MathRunner'/f'{n}.png').is_file(),'Texture '+n)
p=A/'Resources/MathRunnerMap2/PirateCaveBackground.png'
if p.exists():
    binary=p.read_bytes()
    check(binary[:8]==b'\x89PNG\r\n\x1a\n' and struct.unpack('>II',binary[16:24])==(1920,1080),'Cave background actual PNG 1920x1080')

# Geometrical reach is an analytical approximation ONLY, NOT Play Mode.
route=[tuple(map(float,m.groups())) for m in re.finditer(r'new Landing\(([-\d.]+)f,\s*([-\d.]+)f,\s*([-\d.]+)f',setup)]
check(len(route)==13,'13 Map2 platforms')
max_gap=max_rise=0
for i in range(len(route)-1):
    x,y,w=route[i]; nx,ny,nw=route[i+1]
    gap=max(0,nx-nw/2-(x+w/2))
    rise=ny-y
    max_gap=max(max_gap,gap);max_rise=max(max_rise,rise)
    # Gravity after multiplying by Rigidbody2D.gravityScale (default g=-9.81*3).
    v=10; grav=9.81*3
    discriminant=v*v-2*grav*rise
    horizontal=6*(v+math.sqrt(discriminant))/grav if discriminant>=0 else 0
    check(gap<=horizontal-.35,f'Jump {i+1} -> {i+2}: gap {gap:.2f} m, conservative reach {horizontal-.35:.2f} m')
check(max_gap>=1.4 and max_gap<=1.65,f'Medium biggest gap 1.40-1.65: {max_gap:.2f}')
check(max_rise<=.8,f'Medium highest step <=0.80: {max_rise:.2f}')

block=setup.split('private static readonly Vector2[] coins = {',1)[1].split('};',1)[0]
coin_points=[tuple(map(float,m.groups())) for m in re.finditer(r'new Vector2\(([-\d.]+)f,\s*([-\d.]+)f\)',block)]
check(len(coin_points)==8 and len(set(coin_points))==8,'8 unique coins')

station_points=[25.2,64.0,79.2]
for i,x in enumerate(station_points):
    check(any(px-pw/2+.8<=x<=px+pw/2-.8 for px,py,pw in route),f'Math station {i+1} safely within landing')
check('float[] stationXs = { 25.2f, 64.0f, 79.2f }' in setup,'Three planned stations configured')

for px,half,idx in ((46.3,1.35,7),(56.5,1.45,8),(83.2,1.55,12)):
    cx,y,w=route[idx]
    check(px-half>=cx-w/2+.5 and px+half<=cx+w/2-.5,f'Slime patrol [{px-half:.2f},{px+half:.2f}] entirely on platform {idx+1}')
check('float[] patrolSpeeds = { 1.35f, 1.55f, 1.70f }' in setup,'3 speed tiers at Medium')
check('float[] xs = { 51.7f, 60.3f }' in setup,'2 spaced spike groups')
check('int[] landingIndices = { 8, 9 }' in setup,'Spike groups on separate platforms')
for sx,idx in ((51.7,8),(60.3,9)):
    x,y,w=route[idx]
    check(sx-.525>=x-w/2 and sx+.525<=x+w/2,f'Spikes at {sx} grounded on actual platform')
check('42.2f' in setup and 'save.AddComponent<Checkpoint>()' in setup,'Single checkpoint before separated hazards')
check('87.6f' in block and '88.0f' in setup,'End coin and chest in final section')
check('new Vector3(88.0f,top+.50f,0f)' in setup,'Final chest position updated')

# All GUIDs from metadata must remain unique.
guids=[]
for p in A.rglob('*.meta'):
    m=re.search(r'^guid:\s*([0-9a-f]{32})\s*$',p.read_text(errors='replace'),re.M)
    if m:guids.append(m.group(1))
check(len(guids)==len(set(guids)),'.meta GUID values remain unique')

# Basic, self-contained balanced-delimiter audit; not a C# compiler.
for p in (S/'Level02RuntimeSetup.cs',S/'QuizManager.cs',S/'EnemySlime.cs',S/'GameManager.cs',S/'HUDController.cs',S/'MathRunnerBootstrap.cs'):
    code=p.read_text()
    check(code.count('{')==code.count('}'),p.name+' balanced braces')

print(f'STATIC AUDIT: {len(checks)-len(errors)}/{len(checks)} passed (NOT Unity Play Mode).')
print(f'Jump edge gap max {max_gap:.2f}; step rise max {max_rise:.2f}; coins {len(coin_points)}; platforms {len(route)}.')
for err in errors: print('FAIL:',err)
if errors: sys.exit(1)
