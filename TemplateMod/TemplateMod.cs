using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace AuthorName.TemplateMod;

public class TemplateMod : MonoBehaviour
{
    private readonly Harmony _harmony = new(Plugin.Id);

    public static ConfigEntry<int> MyConfigOption { get; private set; } = null!;

    private void Awake()
    {
        MyConfigOption = Plugin.Config.Bind(
            "General",
            "MyStringConfigOption",
            1234,
            "You can use the config file to store options for your mod!"
        );
        
        // TODO: Uncomment this once you have Harmony patches created
        // _harmony.PatchAll();

        Plugin.Logger.LogDebug($"Hello from {Plugin.Name}!");
        Plugin.Logger.LogDebug($"Mod GUID: {Plugin.Id}");
        Plugin.Logger.LogDebug($"Mod version: {Plugin.Version}");
        Plugin.Logger.LogDebug($"Mod DLL location: {Plugin.Info.Location}");
        Plugin.Logger.LogDebug($"MyConfigOption value: {MyConfigOption.Value}");
    }
}