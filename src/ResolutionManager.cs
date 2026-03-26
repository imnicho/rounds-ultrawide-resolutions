using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UltrawideResolutions
{
    internal static class ResolutionManager
    {
        private static readonly Resolution[] UltrawidePresets = new Resolution[]
        {
            MakeRes(2560, 1080),   // 21:9
            MakeRes(2560, 1440),   // 16:9 QHD (commonly needed)
            MakeRes(3440, 1440),   // 21:9 UWQHD
            MakeRes(3840, 1080),   // 32:9
            MakeRes(3840, 1600),   // 21:9 UWQHD+
            MakeRes(3840, 2160),   // 4K (if not listed)
            MakeRes(5120, 1440),   // 32:9 Super Ultrawide
            MakeRes(5120, 2160),   // 5K Ultrawide
            MakeRes(7680, 2160),   // Dual 4K
        };

        public static Resolution[] GetExtraResolutions()
        {
            var extras = new List<Resolution>(UltrawidePresets);

            int cw = ResolutionConfig.CustomWidth.Value;
            int ch = ResolutionConfig.CustomHeight.Value;
            if (cw > 0 && ch > 0)
            {
                bool exists = extras.Any(r => r.width == cw && r.height == ch);
                if (!exists)
                {
                    extras.Add(MakeRes(cw, ch));
                }
            }

            return extras.ToArray();
        }

        public static Resolution[] MergeResolutions(Resolution[] original)
        {
            var result = new List<Resolution>(original);
            var extras = GetExtraResolutions();

            foreach (var extra in extras)
            {
                bool exists = result.Any(r => r.width == extra.width && r.height == extra.height);
                if (!exists)
                {
                    result.Add(extra);
                }
            }

            result.Sort((a, b) =>
            {
                int cmp = a.width.CompareTo(b.width);
                return cmp != 0 ? cmp : a.height.CompareTo(b.height);
            });

            return result.ToArray();
        }

        public static void ApplyResolution(int width, int height, int fullScreenMode)
        {
            if (width <= 0 || height <= 0) return;

            Screen.SetResolution(width, height, (FullScreenMode)fullScreenMode);
            ResolutionConfig.SaveResolution(width, height, fullScreenMode);

            if (Plugin.Instance != null)
            {
                Plugin.Log.LogInfo($"Applied resolution: {width}x{height} (mode: {(FullScreenMode)fullScreenMode})");
            }
        }

        private static Resolution MakeRes(int w, int h)
        {
            var res = new Resolution();
            res.width = w;
            res.height = h;
            res.refreshRate = 60;
            return res;
        }
    }
}
