using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace AuthorName.TemplateMod;

[BepInAutoPlugin]
internal partial class Plugin : BaseUnityPlugin
{
    public new static ManualLogSource Logger { get; private set; } = null!;
    public new static ConfigFile Config { get; private set; } = null!;
    public new static PluginInfo Info { get; private set; } = null!;
    
    public void Awake()
    {
        Logger = base.Logger;
        Config = base.Config;
        Info = base.Info;
        
        DontDestroyOnLoad(new GameObject(Id, typeof(TemplateMod))
        {
            hideFlags = HideFlags.HideAndDontSave
        });
    }
}