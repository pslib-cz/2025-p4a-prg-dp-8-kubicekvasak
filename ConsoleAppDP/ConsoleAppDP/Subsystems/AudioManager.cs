using System;

namespace ConsoleAppDP.Subsystems;

/// <summary>
/// Subsystém pro zvuk - vytvořeno jiným studentem
/// Používá vlastní konvence pojmenování
/// </summary>
public class AudioManager
{
    public void Audio_Initialize()
    {
        Console.WriteLine("  [AudioManager] Inicializuji zvukový systém...");
    }

    public void Audio_LoadSoundPack(string packName)
    {
        Console.WriteLine($"  [AudioManager] Načítám zvukový balíček '{packName}'...");
    }

    public void Audio_PlayBackgroundMusic(string trackName)
    {
        Console.WriteLine($"  [AudioManager] Spouštím hudbu na pozadí: '{trackName}'...");
    }

    public void Audio_SetVolume(float volume)
    {
        Console.WriteLine($"  [AudioManager] Nastavuji hlasitost na {volume * 100}%...");
    }
}
