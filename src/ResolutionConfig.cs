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
        public static ConfigEntry<int> SavedWidth;
        public static ConfigEntry<int> SavedHeight;
        public static ConfigEntry<int> SavedFullScreen;
        public static ConfigEntry<KeyCode> ToggleGuiKey;

        public static void Init(ConfigFile config)
        {
            CustomWidth = config.Bind("Custom", "Width", 0,
                "Custom resolution width. Set to 0 to disable custom resolution.");
            CustomHeight = config.Bind("Custom", "Height", 0,
                "Custom resolution height. Set to 0 to disable custom resolution.");

            ApplyOnLaunch = config.Bind("General", "ApplyOnLaunch", true,
                "Apply saved resolution automatically on game launch.");
            SavedWidth = config.Bind("General", "SavedWidth", 0,
                "Last used resolution width (auto-saved).");
            SavedHeight = config.Bind("General", "SavedHeight", 0,
                "Last used resolution height (auto-saved).");
            SavedFullScreen = config.Bind("General", "SavedFullScreen", -1,
                "Last used fullscreen mode (auto-saved). -1 = use game default.");

            ToggleGuiKey = config.Bind("General", "ToggleGuiKey", KeyCode.F8,
                "Key to toggle the resolution picker overlay.");
        }

        public static void SaveResolution(int width, int height, int fullScreen)
        {
            SavedWidth.Value = width;
            SavedHeight.Value = height;
            SavedFullScreen.Value = fullScreen;
        }
    }
}
