using System;

namespace ConsoleAppDP.Subsystems;

/// <summary>
/// Subsystém pro inventář - vytvořeno jiným studentem
/// Vyhazuje výjimky místo vracení chybových kódů
/// </summary>
public class InventorySystem
{
    public void LoadPlayerInventory(string playerId)
    {
        Console.WriteLine($"  [InventorySystem] Načítám inventář hráče '{playerId}'...");
    }

    public bool VerifyRequiredItems(string[] requiredItems)
    {
        Console.WriteLine($"  [InventorySystem] Kontroluji povinné předměty pro misi...");
        // Simulace - vše OK
        return true;
    }

    public void EquipDefaultWeapon()
    {
        Console.WriteLine("  [InventorySystem] Vybavuji výchozí zbraň...");
    }
}
