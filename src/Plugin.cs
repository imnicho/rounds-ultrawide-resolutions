using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltrawideResolutions
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.VERSION)]
    [BepInProcess("Rounds.exe")]
    public class Plugin : BaseUnityPlugin
    {
        internal static Plugin Instance;
        internal static ConfigFile Cfg;
        internal static ManualLogSource Log;

        private void Awake()
        {
            Instance = this;
            Cfg = Config;
            Log = Logger;

            ResolutionConfig.Init(Config);

            Log.LogInfo($"{PluginInfo.NAME} v{PluginInfo.VERSION} loaded");

            var harmony = new Harmony(PluginInfo.GUID);
            harmony.PatchAll();

            Log.LogInfo("Harmony patches applied");
        }

        private void Update()
        {
            if (Input.GetKeyDown(ResolutionConfig.ToggleGuiKey.Value))
            {
                ResolutionGui.Visible = !ResolutionGui.Visible;
            }
        }

        private void OnGUI()
        {
            ResolutionGui.Draw();
        }
    }

    internal static class PluginInfo
    {
        public const string GUID = "com.nicho.rounds.ultrawideresolutions";
        public const string NAME = "Ultrawide Resolutions";
        public const string VERSION = "1.0.0";
    }
}
