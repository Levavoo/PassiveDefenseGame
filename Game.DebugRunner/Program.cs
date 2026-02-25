using Game.core.Components;
using Game.core.Simulation;

// ===== Create Engine =====
var engine = new SimulationEngine(new SimulationConfig
{
    MapWidth = 50,
    MapHeight = 50,
    FixedDeltaTime = 0.1f,
    RandomSeed = 123
});

// ===== Create Hero =====
var hero = engine.EntityManager.CreateEntity();

hero.Position = new PositionComponent(2, 2, 3);
engine.Map.Occupy(hero.Position.Value);

hero.Stats = new StatsComponent(
    new Attributes(5, 5, 5, 5, 5, 5),
    baseMaxHp: 100f,
    baseHpRegen: 0f,
    baseMaxMp: 50f,
    baseMpRegen: 0f,
    baseAttackPower: 10f,
    attackSpeed: 2f  // 2 attacks per second
);

hero.Movement = new MovementComponent(
    movementSpeed: 1f // 1 tile per second
);

// ===== Create Monster =====
var monster = engine.EntityManager.CreateEntity();

monster.Position = new PositionComponent(33, 33, 3);
engine.Map.Occupy(monster.Position.Value);

monster.Stats = new StatsComponent(
    new Attributes(5, 5, 5, 5, 5, 5),
    baseMaxHp: 200f,   // higher HP so timing visible
    baseHpRegen: 0f,
    baseMaxMp: 0f,
    baseMpRegen: 0f,
    baseAttackPower: 5f,
    attackSpeed: 1f   // 1 attack per second
);

monster.Movement = new MovementComponent(
    movementSpeed: 1f
);

Console.WriteLine("Simulation start");

// Run 50 ticks so we clearly see pacing
engine.RunTicks(200);

Console.WriteLine("Simulation end");