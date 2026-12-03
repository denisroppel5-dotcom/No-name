using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Schwebender Joystick: erscheint dort, wo der Daumen im unteren Bereich aufsetzt. Folgt nur dem ersten Finger.
    public class Joystick : MonoBehaviour
    {
        public const float Radius = 90, DeadZone = 0.15f, ActiveArea = 0.45f;
        int finger = -2; // -2 = keiner, -1 = Maus
        Vector2 origin, knob;
        public Vector2 Direction { get; private set; }
        ShapeView view;
        Canvas canvas;

        public static Joystick Create(Transform parent)
        {
            var rt = Ui.Fill(Ui.Node(parent, "Joystick"));
            var j = rt.gameObject.AddComponent<Joystick>();
            j.view = rt.gameObject.AddShape();
            j.view.paint = j.Paint;
            j.canvas = parent.GetComponentInParent<Canvas>().rootCanvas;
            return j;
        }

        Vector2 ToCanvas(Vector2 screen)
        {
            var s = canvas.scaleFactor;
            return new Vector2(screen.x / s, (Screen.height - screen.y) / s);
        }

        float CanvasH => Screen.height / canvas.scaleFactor;

        /// Setzt den Joystick zurück (z. B. bei Pause – das Loslassen kommt dann nicht an).
        public void Release()
        {
            finger = -2;
            Direction = Vector2.zero;
            view.Redraw();
        }

        void Update()
        {
            if (Time.timeScale == 0)
            {
                if (finger != -2) Release();
                return;
            }
            if (Input.touchCount > 0)
            {
                foreach (var t in Input.touches)
                {
                    var p = ToCanvas(t.position);
                    if (t.phase == TouchPhase.Began && finger == -2) Begin(t.fingerId, p);
                    else if (t.fingerId == finger)
                    {
                        if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) Release();
                        else Drag(p);
                    }
                }
                return;
            }
            var m = ToCanvas(Input.mousePosition);
            if (Input.GetMouseButtonDown(0) && finger == -2) Begin(-1, m);
            else if (finger == -1)
            {
                if (Input.GetMouseButton(0)) Drag(m);
                else Release();
            }
        }

        void Begin(int id, Vector2 p)
        {
            if (p.y < CanvasH * (1 - ActiveArea)) return;
            finger = id;
            origin = knob = p;
            Direction = Vector2.zero;
            view.Redraw();
        }

        void Drag(Vector2 p)
        {
            var off = Vector2.ClampMagnitude(p - origin, Radius);
            knob = origin + off;
            var v = off / Radius;
            Direction = v.magnitude < DeadZone ? Vector2.zero : v;
            view.Redraw();
        }

        void Paint(Painter p)
        {
            if (finger == -2) return;
            p.Circle(origin, Radius, new Color(1, 1, 1, 0.18f), 48);
            p.Arc(origin, Radius, 0, Mathf.PI * 2, 48, new Color(0.1f, 0.1f, 0.2f, 0.6f), 4);
            p.Circle(knob, 38, new Color(1, 1, 1, 0.75f), 32);
            p.Arc(knob, 38, 0, Mathf.PI * 2, 32, new Color(0.1f, 0.1f, 0.2f, 0.9f), 4);
        }
    }

    /// Schwebende Schadenszahl. Weiß normal, gelb und größer bei Krit.
    public class DamageNumber : MonoBehaviour
    {
        float t;
        Text text;

        public static void Spawn(Transform parent, Vector2 at, double amount, bool crit)
        {
            var l = Ui.Label(parent, Math.Round(amount).ToString(), crit ? 44 : 30, crit ? new Color(1, 0.85f, 0.1f) : Color.white);
            var rt = (RectTransform)l.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(160, 60);
            rt.anchoredPosition = new Vector2(at.x + UnityEngine.Random.Range(-20f, 10f), -(at.y - 50));
            l.gameObject.AddComponent<DamageNumber>().text = l;
        }

        void Update()
        {
            t += Time.deltaTime;
            ((RectTransform)transform).anchoredPosition += new Vector2(0, 60 * Time.deltaTime);
            var c = text.color;
            c.a = 1 - t / 0.7f;
            text.color = c;
            if (t >= 0.7f) Destroy(gameObject);
        }
    }

    /// Fenster mit Titel, Textzeilen und Knöpfen. Läuft auch, wenn das Spiel pausiert.
    public static class Overlay
    {
        public static RectTransform Show(Transform parent, string title, IEnumerable<string> lines, params (string id, string text, Color color)[] buttons)
        {
            var root = Ui.Fill(Ui.Node(parent, "Overlay:" + title));
            var dim = root.gameObject.AddComponent<Image>();
            dim.color = new Color(0, 0, 0, 0.55f);
            var box = Ui.Fill(Ui.VBox(root, 24, 0, "Box"));
            box.childAlignment = TextAnchor.MiddleCenter;
            box.childForceExpandWidth = false;
            box.childControlWidth = true;
            Ui.Size(Ui.Node(box.transform, "Spacer"), -1, -1, -1, 1);
            var t = Ui.Label(box.transform, title, 72, Pal.Gold);
            t.name = "Title";
            Ui.Size(t, 700, 90);
            foreach (var line in lines) Ui.Size(Ui.Label(box.transform, line, 38), 700, 50);
            Ui.Size(Ui.Node(box.transform, "Spacer2"), -1, -1, -1, 1);
            foreach (var b in buttons)
            {
                var id = b.id;
                Ui.Button(box.transform, b.text, b.color, new Vector2(420, 110), 44).name = "Btn:" + id;
            }
            Ui.Size(Ui.Node(box.transform, "Bottom"), -1, 90);
            return root;
        }

        public static void OnChoose(RectTransform overlay, Action<string> chosen)
        {
            foreach (var b in overlay.GetComponentsInChildren<Button>())
            {
                var id = b.name.Substring(4);
                b.onClick.AddListener(() => chosen(id));
            }
        }
    }

    /// Anzeige oben: Lebensbalken, Welle, Pause. Boss-Balken nur bei Boss.
    public class Hud : MonoBehaviour
    {
        public event Action PausePressed;
        double hp = 1, maxHp = 1;
        Text waveLabel;
        Enemy boss;
        ShapeView bossBar;
        Text toast;
        float toastTime;

        public static Hud Create(Transform parent)
        {
            var rt = Ui.Fill(Ui.Node(parent, "Hud"));
            var h = rt.gameObject.AddComponent<Hud>();
            var hpBar = ShapeView.Create(rt, p => Bar(p, (float)(h.hp / h.maxHp), new Color(0.3f, 0.85f, 0.35f)), "HpBar");
            Place(hpBar, 24, 24, 400, 40);
            h.waveLabel = Ui.Label(rt, "Welle 1", 40);
            Place(h.waveLabel, 430, 18, 180, 52);
            var pause = Ui.Button(rt, "II", Pal.Leather, new Vector2(80, 80), 40, () => h.PausePressed?.Invoke());
            Place(pause, 620, 10, 80, 80);
            h.bossBar = ShapeView.Create(rt, p =>
            {
                if (h.boss != null) Bar(p, (float)(h.boss.health.hp / h.boss.health.max), new Color(0.9f, 0.2f, 0.3f));
            }, "BossBar");
            Place(h.bossBar, 24, 104, 672, 30);
            h.bossBar.gameObject.SetActive(false);
            h.toast = Ui.Label(rt, "", 34, Pal.Gold);
            h.toast.name = "Toast";
            Place(h.toast, 0, 150, 720, 50);
            return h;
        }

        static void Place(Component c, float x, float y, float w, float hgt)
        {
            var rt = (RectTransform)c.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, hgt);
        }

        static void Bar(Painter p, float f, Color col)
        {
            var r = new Rect(Vector2.zero, p.Size);
            p.Panel(r, new Color(0.1f, 0.1f, 0.15f, 0.8f), 12, Pal.Outline, 4);
            f = Mathf.Clamp01(f);
            if (f > 0.01f) p.Panel(new Rect(4, 4, (r.width - 8) * f, r.height - 8), col, 9, Color.clear, 0);
        }

        public void SetHp(double h, double m)
        {
            hp = h;
            maxHp = m;
            transform.Find("HpBar").GetComponent<ShapeView>().Redraw();
        }

        public void SetWave(int w) => waveLabel.text = "Welle " + w;

        /// Kurze Meldung oben (z. B. gefundene Beute).
        public void Toast(string text, Color color)
        {
            toast.text = text;
            toast.color = color;
            toastTime = 2.5f;
        }

        void Update()
        {
            if (toastTime <= 0) return;
            toastTime -= Time.unscaledDeltaTime;
            if (toastTime <= 0) toast.text = "";
        }

        public void ShowBoss(Enemy e)
        {
            boss = e;
            bossBar.gameObject.SetActive(true);
            e.health.Changed += (_, _) => bossBar.Redraw();
            e.health.Died += () => bossBar.gameObject.SetActive(false);
            bossBar.Redraw();
        }
    }

    /// Der Endlos-Modus: baut Arena, Held, Joystick, HUD und Wellen zusammen.
    public class EndlessRun : MonoBehaviour
    {
        public Hero hero;
        public WaveDirector director;
        Hud hud;
        Rect arena;
        int wavesCleared, gold;
        public readonly List<Item> loot = new();
        readonly System.Random rng = new();
        bool over, testRun;
        RectTransform pauseMenu;
        RectTransform world;

        public static EndlessRun Create(Transform parent)
        {
            var rt = Ui.Fill(Ui.Node(parent, "EndlessRun"));
            var run = rt.gameObject.AddComponent<EndlessRun>();
            run.Build();
            return run;
        }

        void Build()
        {
            Time.timeScale = 1;
            Enemy.All.Clear();
            var size = ((RectTransform)transform).rect.size;
            arena = new Rect(16, 160, size.x - 32, size.y - 180);
            var a = arena;
            Ui.Fill(ShapeView.Create(transform, p => PaintArena(p, a), "Arena"));
            world = Ui.Fill(Ui.Node(transform, "World"));
            hero = Hero.Create(world);
            hero.arena = arena;
            hero.pos = arena.center;
            var sword = SwordAttack.Create(hero);
            sword.Hit += (t, amount, crit) => DamageNumber.Spawn(world, t.pos, amount, crit);
            hero.transform.SetAsLastSibling();
            hero.joystick = Joystick.Create(transform);
            hud = Hud.Create(transform);
            hud.PausePressed += Pause;
            hero.health.Changed += hud.SetHp;
            hud.SetHp(hero.health.hp, hero.health.max);
            hero.health.Died += EndRun;
            director = new WaveDirector { parent = world, hero = hero };
            director.WaveStarted += hud.SetWave;
            director.BossSpawned += hud.ShowBoss;
            director.WaveCleared += w =>
            {
                wavesCleared = w;
                gold += (int)Math.Round(CombatMath.GoldForWave(w) * hero.goldMult);
                if (testRun) return;
                var it = Items.WaveLoot(w, rng);
                if (it == null) return;
                loot.Add(it);
                hud.Toast((CombatMath.BossKind(w) > 0 ? "Boss-Truhe: " : "Beute: ") + Items.Name(it) + " (" + Items.RarityName(it.rarity) + ")",
                    Pal.Hex(Items.RarityColor(it.rarity)).Light(0.3f));
            };
            var start = Math.Max(Ui.UrlInt("wave", 1), 1);
            testRun = start > 1;
            wavesCleared = start - 1;
            director.Start(start);
        }

        static void PaintArena(Painter p, Rect arena)
        {
            Art.Wood(p, new Rect(Vector2.zero, p.Size));
            p.Rect(arena, Pal.Hex("a8825a"));
            for (var i = 0; i < 60; i++)
            {
                var c = arena.position + new Vector2((i * 173f) % arena.width, (i * 311f) % arena.height);
                var r = 8f + (i * 7f) % 9f;
                p.Circle(c, r, Pal.Hex("94704b"), 16);
                p.Arc(c, r, 0, Mathf.PI * 2, 16, Pal.Hex("7d5c3c"), 2);
            }
            p.RectOutline(arena, Pal.WoodDark, 14);
            p.RectOutline(new Rect(arena.x + 7, arena.y + 7, arena.width - 14, arena.height - 14), Pal.Gold.Dark(0.45f), 3);
        }

        void Update()
        {
            if (!over) director.Tick(Time.deltaTime);
        }

        void OnApplicationFocus(bool focus)
        {
            if (!focus) Pause();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) Pause();
        }

        public void Pause()
        {
            if (over || pauseMenu != null) return;
            Time.timeScale = 0;
            hero.joystick.Release();
            pauseMenu = Overlay.Show(transform, "Pause", new[] { "Welle " + director.wave }, ("resume", "Weiter", Pal.Green), ("quit", "Aufgeben", Pal.Red));
            Overlay.OnChoose(pauseMenu, id =>
            {
                Destroy(pauseMenu.gameObject);
                pauseMenu = null;
                Time.timeScale = 1;
                if (id == "quit") EndRun();
            });
        }

        public bool IsPaused => pauseMenu != null;
        public bool IsOver => over;

        void EndRun()
        {
            if (over) return;
            over = true;
            Time.timeScale = 0; // Kampf einfrieren, nur das Ergebnisfenster läuft weiter
            if (testRun)
            {
                var t = Overlay.Show(transform, "Testlauf", new[] { "Bis Welle " + wavesCleared, "(zählt nicht als Rekord)" }, ("menu", "Zur Burg", Pal.Leather));
                Overlay.OnChoose(t, _ => Game.Instance.ShowHome());
                return;
            }
            var result = RunResult.Apply(GameState.Data, wavesCleared, gold, DateTime.Now.ToString("yyyy-MM-dd"));
            var kept = 0;
            foreach (var it in loot)
                if (Items.Add(GameState.Data, it)) kept++;
            SaveSystem.Save();
            var lines = new List<string> { "Welle " + wavesCleared + " geschafft", "+" + gold + " Gold" };
            if (loot.Count > 0)
            {
                var best = loot.OrderByDescending(i => Items.RarityIds.IndexOf(i.rarity)).First();
                lines.Add(loot.Count == 1 ? "Beute: " + Items.Name(best) : "Beute: " + loot.Count + " Teile, bestes " + Items.RarityName(best.rarity));
                if (kept < loot.Count) lines.Add("Inventar voll: " + (loot.Count - kept) + " zu Erz zerlegt");
            }
            if (!result.newRecord) lines.Add("Rekord: Welle " + result.previousRecord);
            var over2 = Overlay.Show(transform, result.newRecord ? "Neuer Rekord!" : "Besiegt!", lines, ("again", "Nochmal", Pal.Green), ("menu", "Zur Burg", Pal.Leather));
            Overlay.OnChoose(over2, id =>
            {
                if (id == "again") Game.Instance.ShowArena();
                else Game.Instance.ShowHome();
            });
        }
    }
}
