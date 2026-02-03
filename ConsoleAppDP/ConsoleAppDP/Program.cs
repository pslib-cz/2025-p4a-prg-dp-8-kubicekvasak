using System;

namespace ConsoleAppDP;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Herní systém - Spouštění misí (Facade Pattern Demo)\n");

        // Vytvoření fasády - jednoduchý přístup ke komplexnímu systému
        var missionLauncher = new MissionFacade();

        // ===== PŘÍKLAD 1: Jednoduché spuštění mise =====
        // Díky fasádě stačí jedno volání místo 15+ různých volání subsystémů
        missionLauncher.StartMission("Záchrana princezny", "castle_map", "player001");

        Console.WriteLine("\n" + new string('=', 50) + "\n");

        // ===== PŘÍKLAD 2: Pokročilý přístup k subsystémům =====
        // Fasáda umožňuje i přímý přístup pro pokročilé uživatele
        Console.WriteLine("=== POKROČILÝ REŽIM ===\n");
        Console.WriteLine("Pokročilý uživatel může přistupovat k subsystémům přímo:");
        
        var audioManager = missionLauncher.GetAudioManager();
        audioManager.Audio_SetVolume(0.5f);
        
        var hudController = missionLauncher.GetHUDController();
        hudController.SetMissionObjective("Nový bonusový cíl!");

        Console.WriteLine("\nKonec demonstrace.");
    }
}
