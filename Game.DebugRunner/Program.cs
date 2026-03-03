using Game.core.Components;
using Game.core.Simulation;
using Game.core.StatusEffects;
using Game.DebugRunner;

// ===== Create Engine =====
Console.WriteLine("Select test:");
Console.WriteLine("1 - Movement Test");
Console.WriteLine("2 - Combat Speed Test");
Console.WriteLine("3 - Balance Test");
Console.WriteLine("4 - DefenceTestRunner");

var key = Console.ReadKey().KeyChar;
Console.WriteLine();

switch (key)
{
    case '1':
        MovementTestRunner.Run();
        break;

    case '2':
        CombatSpeedTestRunner.Run();
        break;

    case '3':
        BalanceTestRunner.Run();
        break;

    case '4':
        DefenceTestRunner.Run();
        break;

    default:
        Console.WriteLine("Invalid selection.");
        break;
}