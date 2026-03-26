using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace UltrawideResolutions.Patches
{
    /// <summary>
    /// Patches MultiOptions.GetBestResolutions() to inject ultrawide resolutions
    /// into the resolution dropdown list.
    /// </summary>
    [HarmonyPatch(typeof(MultiOptions), "GetBestResolutions")]
    internal static class GetBestResolutionsPatch
    {
        [HarmonyPostfix]
        static void Postfix(ref Resolution[] __result)
        {
            __result = ResolutionManager.MergeResolutions(__result);
            Plugin.Log.LogDebug($"Resolution list expanded to {__result.Length} entries");
        }
    }

    /// <summary>
    /// Patches Optionshandler.Start() to apply our saved resolution after the
    /// game loads its own options.
    /// </summary>
    [HarmonyPatch(typeof(Optionshandler), "Start")]
    internal static class OptionshandlerStartPatch
    {
        [HarmonyPostfix]
        static void Postfix()
        {
            if (!ResolutionConfig.ApplyOnLaunch.Value) return;

            int savedW = ResolutionConfig.SavedWidth.Value;
            int savedH = ResolutionConfig.SavedHeight.Value;
            int savedFS = ResolutionConfig.SavedFullScreen.Value;

            if (savedW <= 0 || savedH <= 0) return;

            if (savedFS < 0)
            {
                savedFS = (int)Optionshandler.fullScreen;
            }

            Plugin.Log.LogInfo($"Restoring saved resolution: {savedW}x{savedH} mode={savedFS}");
            ResolutionManager.ApplyResolution(savedW, savedH, savedFS);

            // Sync back to game's static fields so the options menu shows correctly
            var res = new Resolution();
            res.width = savedW;
            res.height = savedH;
            Optionshandler.resolution = res;
        }
    }

    /// <summary>
    /// Patches OptionsButton.SetResolutionAndFullscreen() to intercept resolution
    /// changes made through the game's UI and persist them in our config.
    /// </summary>
    [HarmonyPatch(typeof(OptionsButton), "SetResolutionAndFullscreen")]
    internal static class SetResolutionAndFullscreenPatch
    {
        [HarmonyPostfix]
        static void Postfix(Resolution resolution, Optionshandler.FullScreenOption fullScreenOption)
        {
            ResolutionConfig.SaveResolution(resolution.width, resolution.height, (int)fullScreenOption);
            Plugin.Log.LogDebug($"Resolution changed via game UI: {resolution.width}x{resolution.height}");
        }
    }
}
