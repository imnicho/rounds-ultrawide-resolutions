using UnityEngine;

namespace UltrawideResolutions
{
    internal static class ResolutionGui
    {
        public static bool Visible = false;

        private static Rect windowRect = new Rect(20, 20, 300, 400);
        private static Vector2 scrollPos;
        private static string customW = "";
        private static string customH = "";
        private static bool initialized = false;
        private static int selectedFullScreen = 1;
        private static Resolution[] cachedResolutions;

        private static readonly string[] fullScreenLabels = new string[]
        {
            "Fullscreen",
            "Windowed Fullscreen",
            "Maximized Window",
            "Windowed"
        };

        public static void Draw()
        {
            if (!Visible) return;

            if (!initialized)
            {
                customW = Screen.width.ToString();
                customH = Screen.height.ToString();
                cachedResolutions = null;
                initialized = true;
            }

            windowRect = GUI.Window(94301, windowRect, DrawWindow, "Ultrawide Resolutions");
        }

        private static void DrawWindow(int id)
        {
            if (cachedResolutions == null)
            {
                cachedResolutions = ResolutionManager.MergeResolutions(Screen.resolutions);
            }

            GUILayout.BeginVertical();

            GUILayout.Label("Current: " + Screen.width + "x" + Screen.height);
            GUILayout.Space(4);

            // Fullscreen mode selector
            GUILayout.BeginHorizontal();
            GUILayout.Label("Mode:", GUILayout.Width(40));
            for (int i = 0; i < fullScreenLabels.Length; i++)
            {
                string label = (i == selectedFullScreen) ? "[" + fullScreenLabels[i] + "]" : fullScreenLabels[i];
                if (GUILayout.Button(label))
                {
                    selectedFullScreen = i;
                }
            }
            GUILayout.EndHorizontal();
            GUILayout.Space(4);

            // Preset resolutions
            GUILayout.Label("-- Presets --");

            int columns = 2;
            int col = 0;
            bool inRow = false;

            for (int i = 0; i < cachedResolutions.Length; i++)
            {
                if (col == 0)
                {
                    GUILayout.BeginHorizontal();
                    inRow = true;
                }

                var r = cachedResolutions[i];
                string aspectLabel = GetAspectLabel(r.width, r.height);
                string btnText = r.width + "x" + r.height;
                if (aspectLabel.Length > 0)
                    btnText += " (" + aspectLabel + ")";

                if (GUILayout.Button(btnText))
                {
                    ResolutionManager.ApplyResolution(r.width, r.height, selectedFullScreen);
                    cachedResolutions = null;
                }

                col++;
                if (col >= columns)
                {
                    GUILayout.EndHorizontal();
                    inRow = false;
                    col = 0;
                }
            }

            if (inRow)
            {
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(8);
            GUILayout.Label("-- Custom --");

            GUILayout.BeginHorizontal();
            GUILayout.Label("W:", GUILayout.Width(20));
            customW = GUILayout.TextField(customW, GUILayout.Width(60));
            GUILayout.Label("H:", GUILayout.Width(20));
            customH = GUILayout.TextField(customH, GUILayout.Width(60));

            if (GUILayout.Button("Apply"))
            {
                int w, h;
                if (int.TryParse(customW, out w) && int.TryParse(customH, out h) && w > 0 && h > 0)
                {
                    ResolutionManager.ApplyResolution(w, h, selectedFullScreen);
                    cachedResolutions = null;
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(4);
            GUILayout.Label("Press " + ResolutionConfig.ToggleGuiKey.Value + " to close");

            GUILayout.EndVertical();

            GUI.DragWindow(new Rect(0, 0, 10000, 20));
        }

        private static string GetAspectLabel(int w, int h)
        {
            if (h <= 0) return "";
            float ratio = (float)w / h;

            if (IsClose(ratio, 16f / 9f)) return "16:9";
            if (IsClose(ratio, 16f / 10f)) return "16:10";
            if (IsClose(ratio, 21f / 9f)) return "21:9";
            if (IsClose(ratio, 2560f / 1080f)) return "21:9";
            if (IsClose(ratio, 3440f / 1440f)) return "21:9";
            if (IsClose(ratio, 32f / 9f)) return "32:9";
            if (IsClose(ratio, 5f / 4f)) return "5:4";
            if (IsClose(ratio, 4f / 3f)) return "4:3";
            if (IsClose(ratio, 3f / 2f)) return "3:2";

            return "";
        }

        private static bool IsClose(float a, float b)
        {
            return System.Math.Abs(a - b) < 0.05f;
        }
    }
}
