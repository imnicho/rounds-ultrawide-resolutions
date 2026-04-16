using BepInEx.Configuration;
using UnityEngine;
using System.Collections.Generic;

namespace UltrawideResolutions
{
    internal static class ResolutionConfig
    {
        public static ConfigEntry<int> CustomWidth;
        public static ConfigEntry<int> CustomHeight;
        public static ConfigEntry<bool> ApplyOnLaunch;
        public static ConfigEntry<KeyCode> ToggleGuiKey;

        private const string SavedWidthKey = "UltrawideResolutions_SavedWidth";
        private const string SavedHeightKey = "UltrawideResolutions_SavedHeight";
        private const string SavedFullScreenKey = "UltrawideResolutions_SavedFullScreen";

        public static void Init(ConfigFile config)
        {
            CustomWidth = config.Bind("Custom", "Width", 0,
                "Custom resolution width. Set to 0 to disable custom resolution.");
            CustomHeight = config.Bind("Custom", "Height", 0,
                "Custom resolution height. Set to 0 to disable custom resolution.");

            ApplyOnLaunch = config.Bind("General", "ApplyOnLaunch", true,
                "Apply saved resolution automatically on game launch.");

            ToggleGuiKey = config.Bind("General", "ToggleGuiKey", KeyCode.F8,
                "Key to toggle the resolution picker overlay.");
        }

        public static int GetSavedWidth() => PlayerPrefs.GetInt(SavedWidthKey, 0);
        public static int GetSavedHeight() => PlayerPrefs.GetInt(SavedHeightKey, 0);
        public static int GetSavedFullScreen() => PlayerPrefs.GetInt(SavedFullScreenKey, -1);

        public static void SaveResolution(int width, int height, int fullScreen)
        {
            PlayerPrefs.SetInt(SavedWidthKey, width);
            PlayerPrefs.SetInt(SavedHeightKey, height);
            PlayerPrefs.SetInt(SavedFullScreenKey, fullScreen);
            PlayerPrefs.Save();
        }
    }
}
