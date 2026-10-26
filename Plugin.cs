using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.Reflection;

namespace DiskCardGame;

[BepInPlugin(GUID, NAME, VERSION)]
[BepInDependency("community.inscryption.patch")]
[BepInDependency("cyantist.inscryption.api")]
public class Plugin : BaseUnityPlugin
{
    public const string GUID = "chytridi05.inscryption.3drenderer";
    public const string NAME = "3DRenderer";
    public const string VERSION = "0.0.1";
    internal static ManualLogSource Log;
    private void Awake() 
    {
        Log = Logger;
        harmony.PatchAll(Assembly.GetExecutingAssembly());
        Log.LogInfo("Loaded " + NAME + VERSION);
    }
    private static readonly Harmony harmony = new(GUID);
}
