using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Hauptbildschirm im Mittelalter-Look: Kopfzeile, Seite, Reiter unten (Held · Reisen · Base · Fortschritt).
    public class Home : MonoBehaviour
    {
        public static readonly string[] Tabs = { "Held", "Reisen", "Base", "Fortschritt" };
        const float TabBarH = 108f;
        const float HeaderH = 92f;

        readonly Dictionary<string, GameObject> pages = new();
        readonly Dictionary<string, ShapeView> tabViews = new();
        readonly Dictionary<string, Text> tabLabels = new();
        Text title, goldLabel;
        string current = "";
        float secs;
        int ticks;

        public string Current => current;
        public GameObject Page(string t) => pages[t];
        public Button TowerButton { get; private set; }

        public static Home Create(Transform parent)
        {
            var rt = Ui.Fill(Ui.Node(parent, "Home"));
            var h = rt.gameObject.AddComponent<Home>();
            h.Build();
            return h;
        }

        void Build()
        {
            Ui.Fill(ShapeView.Create(transform, p => Art.Wood(p, new Rect(Vector2.zero, p.Size)), "Wood"));
            var content = Ui.Fill(Ui.Node(transform, "Content"), 0, HeaderH, 0, TabBarH);
            foreach (var t in Tabs)
            {
                var holder = Ui.Fill(Ui.Node(content, "Page_" + t));
                switch (t)
                {
                    case "Held": Ui.Fill(HeroPage.Create(holder)); break;
                    case "Reisen": PageReisen(holder); break;
                    case "Base": Ui.Fill(BasePage.Create(holder)); break;
                    case "Fortschritt": PageProgress(holder); break;
                }
                holder.gameObject.SetActive(false);
                pages[t] = holder.gameObject;
            }
            Header();
            TabBar();
            Select("Reisen");
        }

        void Update()
        {
            secs += Time.unscaledDeltaTime;
            if (secs < 1f) return;
            secs = 0;
            Economy.Tick(GameState.Data, Economy.Now());
            RefreshHeader();
            if (++ticks % 30 == 0) SaveSystem.Save();
        }

        public void Select(string t)
        {
            current = t;
            foreach (var k in Tabs) pages[k].SetActive(k == t);
            foreach (var v in tabViews.Values) v.Redraw();
            foreach (var kv in tabLabels) kv.Value.color = kv.Key == t ? Pal.Gold : TabOff;
            if (title != null) title.text = t;
            if (t == "Base") pages[t].GetComponentInChildren<BasePage>().Refresh();
            if (t == "Held") pages[t].GetComponentInChildren<HeroPage>().Refresh();
        }

        static readonly Color Bar = Pal.Hex("2b1a0d");
        static readonly Color TabOff = Pal.Hex("b9a588");

        /// Schlichte, dunkle Kopfzeile: Titel links, Gold als Pille rechts.
        void Header()
        {
            var bar = Ui.Top(Ui.Node(transform, "Header"), HeaderH);
            Ui.Fill(ShapeView.Create(bar, p =>
            {
                var r = new Rect(Vector2.zero, p.Size);
                p.Rect(r, Bar);
                p.Rect(new Rect(0, r.height - 3, r.width, 3), new Color(Pal.Gold.r, Pal.Gold.g, Pal.Gold.b, 0.45f));
                // Gold-Pille
                var pill = new Rect(r.width - 204, r.height / 2 - 28, 180, 56);
                p.Panel(pill, Pal.Hex("1a0f07"), 28, new Color(Pal.Gold.r, Pal.Gold.g, Pal.Gold.b, 0.5f), 2);
                var coin = new Vector2(pill.x + 30, pill.center.y);
                p.Circle(coin, 19, Pal.Gold.Dark(0.3f), 24);
                p.Circle(coin, 15, Pal.Gold, 24);
                p.Circle(coin + new Vector2(-4, -4), 5, Pal.Gold.Light(0.5f), 12);
            }, "Bg"));
            title = Ui.Fill(Ui.Label(bar, "", 44, Pal.Gold, true, TextAnchor.MiddleLeft), 28, 0, 260, 0);
            goldLabel = Ui.Label(bar, "", 30, Pal.Cream, false, TextAnchor.MiddleRight);
            var grt = goldLabel.rectTransform;
            grt.anchorMin = grt.anchorMax = new Vector2(1, 0.5f);
            grt.pivot = new Vector2(1, 0.5f);
            grt.sizeDelta = new Vector2(150, 50);
            grt.anchoredPosition = new Vector2(-42, 0);
            goldLabel.name = "GoldLabel";
            RefreshHeader();
        }

        public void RefreshHeader() => goldLabel.text = Ui.Short(GameState.Data.gold);

        /// Moderne Reiterleiste: Symbol mittig, Name darunter, aktiver Reiter mit heller Pille.
        void TabBar()
        {
            var bar = Ui.Bottom(Ui.HBox(transform, 6, 0, "TabBar"), TabBarH);
            bar.padding = new RectOffset(10, 10, 10, 10);
            bar.childForceExpandWidth = true;
            bar.childForceExpandHeight = true;
            var back = ShapeView.Create(bar.transform, p =>
            {
                var r = new Rect(Vector2.zero, p.Size);
                p.Rect(r, Bar);
                p.Rect(new Rect(0, 0, r.width, 3), new Color(Pal.Gold.r, Pal.Gold.g, Pal.Gold.b, 0.45f));
            }, "Back");
            // reicht nach unten bis unter den Home-Balken des iPhones
            Ui.Fill(back, 0, 0, 0, -400);
            back.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            foreach (var t in Tabs)
            {
                var tab = t;
                var node = Ui.Node(bar.transform, "Tab:" + t);
                Ui.Size(node, -1, -1, 1);
                var bg = ShapeView.Create(node, p =>
                {
                    var on = current == tab;
                    var r = new Rect(Vector2.zero, p.Size);
                    if (on) p.Panel(new Rect(r.x + 4, r.y + 2, r.width - 8, r.height - 4), Pal.Leather.Dark(0.1f), 22, new Color(Pal.Gold.r, Pal.Gold.g, Pal.Gold.b, 0.6f), 2);
                    // Symbol genau mittig im oberen Teil, passend in ein 50er-Feld
                    const float box = 56f;
                    var s = box / 66f;
                    var c = new Vector2(r.width / 2, 6 + box / 2 + 7 * s);
                    Art.TabIcon(p, tab, c, s, on ? Pal.Gold : TabOff);
                }, "Bg");
                Ui.Fill(bg);
                bg.raycastTarget = true;
                var label = Ui.Label(node, t, 21, TabOff, false);
                Ui.Fill(label, 0, 66, 0, 2);
                tabLabels[t] = label;
                var b = node.gameObject.AddComponent<Button>();
                b.targetGraphic = bg;
                var cb = b.colors;
                cb.pressedColor = new Color(0.8f, 0.8f, 0.8f);
                b.colors = cb;
                b.onClick.AddListener(() => Select(tab));
                tabViews[t] = bg;
            }
        }

        void PageReisen(RectTransform root)
        {
            var content = Ui.Scroll(root, out var sr, 0);
            Ui.Fill(sr);
            var map = WorldMap.Create(content.transform);
            // Karte startet unten (bei der Burg)
            sr.verticalNormalizedPosition = 0;
            if (Game.Instance != null) Game.Instance.StartCoroutine(Game.NextFrame(() => sr.verticalNormalizedPosition = 0));
            // Infofeld unten
            var info = Ui.VBox(root, 6, 22, "Info");
            Ui.Bottom(info, 218, 12);
            var irt = (RectTransform)info.transform;
            irt.offsetMin = new Vector2(16, irt.offsetMin.y);
            irt.offsetMax = new Vector2(-16, irt.offsetMax.y);
            Ui.Panel(info.transform, Pal.Parchment);
            info.childAlignment = TextAnchor.MiddleCenter;
            var tTitle = Ui.Ink(info.transform, "", 34);
            var desc = Ui.Ink(info.transform, "", 22);
            var go = Ui.Button(info.transform, "Betreten", Pal.Green, new Vector2(300, 76), 40, () => Game.Instance.ShowArena());
            go.name = "WaveTower";
            info.childForceExpandWidth = false;
            TowerButton = go;
            void Show(string id)
            {
                if (id == "turm" || id == "heimat")
                {
                    var rec = GameState.Data.endlessRecord;
                    tTitle.text = "Turm der Wellen";
                    desc.text = "Endlose Wellen, alle 5 Wellen ein Boss. " + (rec > 0 ? "Rekord: Welle " + rec : "Noch kein Rekord.");
                    go.gameObject.SetActive(true);
                }
                else
                {
                    foreach (var w in WorldMap.Worlds)
                        if (w.id == id)
                        {
                            tTitle.text = w.name;
                            desc.text = w.desc + "\nDungeons öffnen bald.";
                        }
                    go.gameObject.SetActive(false);
                }
            }
            map.PlaceTapped += Show;
            Show("turm");
            Ui.Size(tTitle, 620, 44);
            Ui.Size(desc, 620, 60);
        }

        void PageProgress(RectTransform root)
        {
            var box = Ui.Scroll(root, out var sr, 22, 28);
            Ui.Fill(sr);
            var rec = GameState.Data.endlessRecord;
            var gold = (long)GameState.Data.gold;
            var ms = new (string id, string name, long have, long need)[]
            {
                ("wave10", "Welle 10 im Turm", rec, 10),
                ("wave25", "Welle 25 im Turm", rec, 25),
                ("wave50", "Welle 50 im Turm", rec, 50),
                ("gold1000", "1.000 Gold gesammelt", gold, 1000),
            };
            foreach (var m in ms)
            {
                var p = Parchment(box.transform, m.name, System.Math.Min(m.have, m.need) + " / " + m.need);
                var f = (float)System.Math.Min(m.have, m.need) / m.need;
                Ui.Progress(p, () => f).name = "Milestone_" + m.id;
            }
            Parchment(box.transform, "Bald mehr", "Artefakte, Base-Stufen, Dungeons … kommen mit den nächsten Phasen.");
        }

        static Transform Parchment(Transform parent, string title, string text)
        {
            var v = Ui.VBox(parent, 10, 24, "Parchment");
            Ui.Panel(v.transform, Pal.Parchment);
            Ui.Size(Ui.Ink(v.transform, title, 36), -1, 44);
            if (text != "") Ui.Size(Ui.Ink(v.transform, text, 24), -1, 32);
            return v.transform;
        }
    }
}
