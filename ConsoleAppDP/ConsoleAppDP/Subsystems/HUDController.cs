using System;

namespace ConsoleAppDP.Subsystems;

/// <summary>
/// Subsystém pro HUD (Head-Up Display) - vytvořeno jiným studentem
/// Další odlišný styl implementace
/// </summary>
public class HUDController
{
    private bool _isVisible = false;

    public void CreateHUDElements()
    {
        Console.WriteLine("  [HUDController] Vytvářím prvky HUD (zdraví, mana, minimapa)...");
    }

    public void ShowHUD()
    {
        _isVisible = true;
        Console.WriteLine("  [HUDController] Zobrazuji HUD...");
    }

    public void SetMissionObjective(string objective)
    {
        Console.WriteLine($"  [HUDController] Nastavuji cíl mise: '{objective}'...");
    }

    public void UpdateHealthBar(int health)
    {
        Console.WriteLine($"  [HUDController] Aktualizuji ukazatel zdraví: {health} HP...");
    }
}
