using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NoName
{
    /// Startpunkt: baut Bildschirm (720 breit, Hochformat), lädt den Spielstand und wechselt zwischen Burg und Kampf.
    public class Game : MonoBehaviour
    {
        public static Game Instance { get; private set; }
        public Canvas Canvas { get; private set; }
        public Home Home { get; private set; }
        public EndlessRun Run { get; private set; }
        RectTransform screen;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void NoNameWatchVisibility(string objectName);
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (Instance != null || !Application.isPlaying) return;
            new GameObject("Game").AddComponent<Game>();
        }

        void Awake()
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            BuildCanvas();
            SaveSystem.Load();
            // Test-Schalter: ?loot=8 legt 8 zufällige Teile in den Rucksack (nur wenn er leer ist)
            var n = Ui.UrlInt("loot", 0);
            if (n > 0 && GameState.Data.items.Count == 0)
            {
                var rng = new System.Random();
                for (var i = 0; i < n; i++) Items.Add(GameState.Data, Items.Roll(Items.RollRarity(Items.ChestWeights(60), rng), 1, rng, rng.Next(4) == 0));
            }
#if UNITY_WEBGL && !UNITY_EDITOR
            NoNameWatchVisibility(gameObject.name);
#endif
            ShowHome();
        }

        void BuildCanvas()
        {
            var go = new GameObject("Canvas", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            Canvas = go.AddComponent<Canvas>();
            Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720, 1280);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0; // Breite ist immer 720, Höhe wächst mit dem Handy
            go.AddComponent<GraphicRaycaster>();
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                es.transform.SetParent(transform, false);
            }
            screen = Ui.Fill(Ui.Node(go.transform, "Screen"));
            // Kamera nur für den braunen Hintergrund (die Oberfläche liegt darüber)
            var cam = new GameObject("Camera").AddComponent<Camera>();
            cam.transform.SetParent(transform, false);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Pal.Hex("2b1a0d");
            cam.cullingMask = 0;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern float NoNameSafeTop();
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern float NoNameSafeBottom();
#else
        static float NoNameSafeTop() => 0;
        static float NoNameSafeBottom() => 0;
#endif
        Vector2 safe = new(-1, -1);

        /// Hält die Oberfläche aus Notch und Home-Balken heraus (Hintergrund läuft bis zum Rand).
        void Update()
        {
            var s = new Vector2(NoNameSafeTop(), NoNameSafeBottom());
            if (s == safe) return;
            safe = s;
            var h = 720f * Screen.height / Mathf.Max(Screen.width, 1);
            screen.offsetMax = new Vector2(0, -s.x * h);
            screen.offsetMin = new Vector2(0, s.y * h);
        }

        void Clear()
        {
            foreach (Transform c in screen) Destroy(c.gameObject);
            Home = null;
            Run = null;
            Enemy.All.Clear();
            Time.timeScale = 1;
        }

        public void ShowHome()
        {
            Clear();
            Home = Home.Create(screen);
        }

        public void ShowArena()
        {
            Clear();
            StartCoroutine(NextFrame(() => Run = EndlessRun.Create(screen)));
        }

        public static IEnumerator NextFrame(Action a)
        {
            yield return null;
            a();
        }

        // Speichern, wenn die App in den Hintergrund geht
        void OnApplicationPause(bool paused)
        {
            if (paused) SaveSystem.Save();
        }

        void OnApplicationFocus(bool focus)
        {
            if (!focus) SaveSystem.Save();
        }

        /// Wird aus dem Browser aufgerufen (Safari meldet App-Wechsel nur über "visibilitychange").
        public void OnPageHidden(string _)
        {
            SaveSystem.Save();
            if (Run != null) Run.Pause();
        }
    }
}
