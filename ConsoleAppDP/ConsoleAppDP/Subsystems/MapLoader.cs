using System;

namespace ConsoleAppDP.Subsystems;

/// <summary>
/// Subsystém pro načítání mapy - vytvořeno jiným studentem
/// Má vlastní specifické názvy metod a způsob práce
/// </summary>
public class MapLoader
{
    public void InitializeMapEngine()
    {
        Console.WriteLine("  [MapLoader] Inicializace herního enginu pro mapy...");
    }

    public bool LoadMapFromFile(string mapName)
    {
        Console.WriteLine($"  [MapLoader] Načítám mapu '{mapName}' ze souboru...");
        // Simulace načítání
        return true;
    }

    public void SetupMapCollisions()
    {
        Console.WriteLine("  [MapLoader] Nastavuji kolize na mapě...");
    }
}
