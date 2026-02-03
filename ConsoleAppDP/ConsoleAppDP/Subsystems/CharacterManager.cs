using System;

namespace ConsoleAppDP.Subsystems;

/// <summary>
/// Subsystém pro správu postav - vytvořeno jiným studentem
/// Používá odlišný styl pojmenování a parametrů
/// </summary>
public class CharacterManager
{
    public void SpawnPlayer(int x, int y)
    {
        Console.WriteLine($"  [CharacterManager] Vytvářím hráče na pozici [{x}, {y}]...");
    }

    public void SpawnEnemies(int count)
    {
        Console.WriteLine($"  [CharacterManager] Generuji {count} nepřátel...");
    }

    public void InitializeAI()
    {
        Console.WriteLine("  [CharacterManager] Aktivuji AI pro NPC...");
    }
}
