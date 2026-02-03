using System;
using ConsoleAppDP.Subsystems;

namespace ConsoleAppDP;

/// <summary>
/// Fasáda pro spouštění herních misí
/// Zapouzdřuje všechny subsystémy hry a poskytuje jednoduché rozhraní
/// 
/// FACADE PATTERN:
/// - Poskytuje zjednodušené rozhraní ke skupině složitých subsystémů
/// - Klient nemusí znát detaily jednotlivých subsystémů
/// - Subsystémy jsou stále dostupné pro pokročilé uživatele
/// </summary>
public class MissionFacade
{
    // Všechny subsystémy - každý vytvořen jiným studentem, různé konvence
    private readonly MapLoader _mapLoader;
    private readonly CharacterManager _characterManager;
    private readonly InventorySystem _inventorySystem;
    private readonly AudioManager _audioManager;
    private readonly HUDController _hudController;

    public MissionFacade()
    {
        // Vytvořit instance všech subsystémů
        _mapLoader = new MapLoader();
        _characterManager = new CharacterManager();
        _inventorySystem = new InventorySystem();
        _audioManager = new AudioManager();
        _hudController = new HUDController();
    }

    /// <summary>
    /// Hlavní metoda fasády - spustí misi jedním voláním
    /// Skryje složitost jednotlivých subsystémů
    /// </summary>
    public void StartMission(string missionName, string mapName, string playerId)
    {
        Console.WriteLine($"=== SPOUŠTÍM MISI: {missionName} ===\n");

        // 1. Načíst mapu
        Console.WriteLine("[KROK 1] Načítání mapy...");
        _mapLoader.InitializeMapEngine();
        _mapLoader.LoadMapFromFile(mapName);
        _mapLoader.SetupMapCollisions();
        Console.WriteLine();

        // 2. Inicializovat postavy
        Console.WriteLine("[KROK 2] Inicializace postav...");
        _characterManager.SpawnPlayer(100, 100);
        _characterManager.SpawnEnemies(5);
        _characterManager.InitializeAI();
        Console.WriteLine();

        // 3. Zkontrolovat inventář
        Console.WriteLine("[KROK 3] Kontrola inventáře...");
        _inventorySystem.LoadPlayerInventory(playerId);
        _inventorySystem.VerifyRequiredItems(new[] { "Meč", "Lektvar" });
        _inventorySystem.EquipDefaultWeapon();
        Console.WriteLine();

        // 4. Spustit zvukové efekty
        Console.WriteLine("[KROK 4] Nastavení zvuku...");
        _audioManager.Audio_Initialize();
        _audioManager.Audio_LoadSoundPack("mission01_sounds");
        _audioManager.Audio_SetVolume(0.8f);
        _audioManager.Audio_PlayBackgroundMusic("epic_battle_theme");
        Console.WriteLine();

        // 5. Nastavit HUD
        Console.WriteLine("[KROK 5] Nastavení HUD...");
        _hudController.CreateHUDElements();
        _hudController.SetMissionObjective($"Dokončete misi: {missionName}");
        _hudController.UpdateHealthBar(100);
        _hudController.ShowHUD();
        Console.WriteLine();

        Console.WriteLine($"=== MISE '{missionName}' ÚSPĚŠNĚ SPUŠTĚNA ===");
    }

    // Pokročilý přístup - jednotlivé subsystémy jsou stále dostupné
    public MapLoader GetMapLoader() => _mapLoader;
    public CharacterManager GetCharacterManager() => _characterManager;
    public InventorySystem GetInventorySystem() => _inventorySystem;
    public AudioManager GetAudioManager() => _audioManager;
    public HUDController GetHUDController() => _hudController;
}
