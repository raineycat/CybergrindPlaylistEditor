using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace MusicMetaMod;

[BepInPlugin(_modId, "MusicMeta", "1.0.0")]
public class MusicMetaMod : BaseUnityPlugin
{
    private const string _modId = "uk.reddust.ultrakill.musicmeta";
    
    private void Awake()
    {
        Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), _modId);
    }
}