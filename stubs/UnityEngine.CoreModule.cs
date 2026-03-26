// Minimal Unity stubs for compilation only
using System;

namespace UnityEngine
{
    public class Object
    {
        public string name;
        public static void Destroy(Object obj) { }
        public static void DontDestroyOnLoad(Object target) { }
        public static bool op_Inequality(Object x, Object y) => true;
        public static bool op_Equality(Object x, Object y) => false;
        public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation, Transform parent) where T : Object => default(T);
    }

    public class Component : Object
    {
        public Transform transform => null;
        public GameObject gameObject => null;
        public T GetComponent<T>() => default(T);
        public T GetComponentInChildren<T>() => default(T);
        public T[] GetComponentsInChildren<T>() => null;
    }

    public class Behaviour : Component
    {
        public bool enabled { get; set; }
    }

    public class MonoBehaviour : Behaviour
    {
        public Coroutine StartCoroutine(System.Collections.IEnumerator routine) => null;
    }

    public class Transform : Component
    {
        public Vector3 position { get; set; }
        public Quaternion rotation { get; set; }
        public Transform parent => null;
        public int childCount => 0;
        public Transform GetChild(int index) => null;
    }

    public class GameObject : Object
    {
        public Transform transform => null;
        public void SetActive(bool value) { }
        public T GetComponent<T>() => default(T);
        public T GetComponentInChildren<T>() => default(T);
    }

    public class Coroutine : YieldInstruction { }
    public class YieldInstruction { }

    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y) { this.x = x; this.y = y; }
    }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
    }

    public struct Quaternion
    {
        public float x, y, z, w;
    }

    public struct Resolution
    {
        public int width { get; set; }
        public int height { get; set; }
        public int refreshRate { get; set; }
    }

    public enum FullScreenMode
    {
        ExclusiveFullScreen = 0,
        FullScreenWindow = 1,
        MaximizedWindow = 2,
        Windowed = 3
    }

    public static class Screen
    {
        public static Resolution[] resolutions => new Resolution[0];
        public static Resolution currentResolution => new Resolution();
        public static int width => 1920;
        public static int height => 1080;
        public static void SetResolution(int width, int height, FullScreenMode fullscreenMode) { }
        public static void SetResolution(int width, int height, bool fullscreen) { }
    }

    public static class Input
    {
        public static bool GetKeyDown(KeyCode key) => false;
        public static bool GetKeyUp(KeyCode key) => false;
    }

    public enum KeyCode
    {
        None = 0, Escape = 27, Return = 13, Space = 32,
        F1 = 282, F2 = 283, F3 = 284, F4 = 285, F5 = 286,
        F6 = 287, F7 = 288, F8 = 289, F9 = 290, F10 = 291,
        F11 = 292, F12 = 293
    }

    public static class PlayerPrefs
    {
        public static int GetInt(string key, int defaultValue = 0) => defaultValue;
        public static float GetFloat(string key, float defaultValue = 0f) => defaultValue;
        public static void SetInt(string key, int value) { }
        public static void SetFloat(string key, float value) { }
        public static void Save() { }
    }

    public static class QualitySettings
    {
        public static int vSyncCount { get; set; }
    }

    public static class Application
    {
        public static string productName => "";
    }

    public class GUILayout
    {
        public static void BeginArea(Rect screenRect) { }
        public static void EndArea() { }
        public static void BeginHorizontal(params GUILayoutOption[] options) { }
        public static void EndHorizontal() { }
        public static void BeginVertical(params GUILayoutOption[] options) { }
        public static void EndVertical() { }
        public static void Label(string text, params GUILayoutOption[] options) { }
        public static void Label(string text, GUIStyle style, params GUILayoutOption[] options) { }
        public static string TextField(string text, params GUILayoutOption[] options) => text;
        public static bool Button(string text, params GUILayoutOption[] options) => false;
        public static void Space(float pixels) { }
        public static void FlexibleSpace() { }
        public static GUILayoutOption Width(float width) => null;
        public static GUILayoutOption Height(float height) => null;
        public static GUILayoutOption MaxWidth(float maxWidth) => null;
    }

    public class GUILayoutOption { }

    public class GUI
    {
        public static GUISkin skin { get; set; }
        public static Color color { get; set; }
        public static Color backgroundColor { get; set; }
        public static void Box(Rect position, string text) { }
        public static void Label(Rect position, string text) { }
        public static void DragWindow(Rect position) { }
        public static Rect Window(int id, Rect clientRect, WindowFunction func, string text) => clientRect;
        public delegate void WindowFunction(int id);
    }

    public struct Rect
    {
        public float x, y, width, height;
        public Rect(float x, float y, float width, float height)
        {
            this.x = x; this.y = y; this.width = width; this.height = height;
        }
    }

    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b, float a = 1f) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static Color white => new Color(1, 1, 1);
        public static Color black => new Color(0, 0, 0);
        public static Color gray => new Color(0.5f, 0.5f, 0.5f);
        public static Color clear => new Color(0, 0, 0, 0);
    }

    public class GUIStyle
    {
        public int fontSize { get; set; }
        public TextAnchor alignment { get; set; }
        public GUIStyleState normal { get; set; }
        public RectOffset padding { get; set; }
        public RectOffset margin { get; set; }
        public GUIStyle() { normal = new GUIStyleState(); }
        public GUIStyle(GUIStyle other) { normal = new GUIStyleState(); }
    }

    public class GUIStyleState
    {
        public Color textColor { get; set; }
        public Texture2D background { get; set; }
    }

    public class GUISkin
    {
        public GUIStyle label => new GUIStyle();
        public GUIStyle button => new GUIStyle();
        public GUIStyle textField => new GUIStyle();
        public GUIStyle box => new GUIStyle();
        public GUIStyle window => new GUIStyle();
    }

    public class Texture2D : Texture
    {
        public Texture2D(int width, int height) { }
        public void SetPixel(int x, int y, Color color) { }
        public void Apply() { }
    }

    public class Texture { }

    public class RectOffset
    {
        public int left { get; set; }
        public int right { get; set; }
        public int top { get; set; }
        public int bottom { get; set; }
        public RectOffset() { }
        public RectOffset(int left, int right, int top, int bottom) { this.left = left; this.right = right; this.top = top; this.bottom = bottom; }
    }

    public enum TextAnchor
    {
        UpperLeft, UpperCenter, UpperRight,
        MiddleLeft, MiddleCenter, MiddleRight,
        LowerLeft, LowerCenter, LowerRight
    }

    public enum EventType { Repaint, MouseDown }
    public class Event
    {
        public static Event current => new Event();
        public EventType type => EventType.Repaint;
    }
}
