using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Hauptbildschirm im Mittelalter-Look: Kopfzeile, Seite, Reiter unten (Held · Reisen · Base · Fortschritt).
    public class Home : MonoBehaviour
    {
        public static readonly string[] Tabs = { "Held", "Reisen", "Base", "Fortschritt" };
        const float TabBarH = 124f;
        const float HeaderH = 176f;

        readonly Dictionary<string, GameObject> pages = new();
        readonly Dictionary<string, ShapeView> tabViews = new();
        readonly Dictionary<string, Text> tabLabels = new();
        Text title, goldLabel;
        readonly Dictionary<string, Text> resLabels = new();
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
            // reicht über Notch und Home-Balken hinaus
            Ui.Fill(ShapeView.Create(transform, p => Art.NavyBg(p, new Rect(Vector2.zero, p.Size)), "Background"), 0, -300, 0, -300);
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

        static readonly Color TabOff = Pal.Muted;
        static readonly string[] HeaderRes = { "gold", "wood", "stone", "ore", "food" };

        /// Kopfzeile: Wappen + Seitenname, darunter Rohstoff-Kästchen (Symbol, Name, Menge).
        void Header()
        {
            var bar = Ui.Top(Ui.Node(transform, "Header"), HeaderH);
            Ui.Fill(ShapeView.Create(bar, p =>
            {
                var r = new Rect(Vector2.zero, p.Size);
                // Wappen
                var c = new Vector2(52, 42);
                var shield = new[] { c + new Vector2(-24, -26), c + new Vector2(24, -26), c + new Vector2(24, 4), c + new Vector2(0, 30), c + new Vector2(-24, 4) };
                Art.Poly(p, shield, Pal.Hex("2a4a7a"), 3);
                p.Polygon(new[] { c + new Vector2(-18, -20), c + new Vector2(18, -20), c + new Vector2(18, 2), c + new Vector2(0, 22), c + new Vector2(-18, 2) }, Pal.Hex("35609c"));
                Art.Poly(p, new[] { c + new Vector2(-10, -8), c + new Vector2(-4, -14), c + new Vector2(0, -6), c + new Vector2(4, -14), c + new Vector2(10, -8), c + new Vector2(8, 6), c + new Vector2(-8, 6) }, Pal.Gold, 2);
                // Rohstoff-Kästchen
                const float gap = 8, x0 = 16, y0 = 84, h = 80;
                var w = (r.width - 2 * x0 - gap * (HeaderRes.Length - 1)) / HeaderRes.Length;
                for (var i = 0; i < HeaderRes.Length; i++)
                {
                    var box = new Rect(x0 + i * (w + gap), y0, w, h);
                    p.Panel(box, Pal.Card, 16, Pal.GoldA(0.25f), 2);
                    p.Panel(new Rect(box.x + 3, box.y + 3, box.width - 6, box.height * 0.45f), new Color(1, 1, 1, 0.04f), 13, Color.clear, 0);
                    if (HeaderRes[i] != "gold") Art.ResourceIcon(p, HeaderRes[i], new Vector2(box.x + 20, box.y + 26), 10);
                }
            }, "Bg"));
            title = Ui.Label(bar, "", 40, Pal.Gold, true, TextAnchor.MiddleLeft);
            Place(title, 92, 14, 420, 56);
            const float gx = 16, gy = 84, gg = 8;
            var bw = (720 - 2 * gx - gg * (HeaderRes.Length - 1)) / HeaderRes.Length;
            for (var i = 0; i < HeaderRes.Length; i++)
            {
                var res = HeaderRes[i];
                var name = Ui.Label(bar, Economy.ResNames.TryGetValue(res, out var n) ? n : "Gold", 17, Pal.Muted, false, TextAnchor.MiddleLeft);
                Place(name, gx + i * (bw + gg) + 44, gy + 12, bw - 48, 28);
                var val = Ui.Label(bar, "0", 26, Pal.Text, false, TextAnchor.MiddleCenter);
                Place(val, gx + i * (bw + gg), gy + 40, bw, 36);
                resLabels[res] = val;
                if (res == "gold")
                {
                    var coin = Sprites.Image(bar, "rpg_moneygold", "GoldIcon");
                    coin.preserveAspect = true;
                    Place(coin, gx + i * (bw + gg) + 3, gy + 8, 36, 36);
                    goldLabel = val;
                    goldLabel.name = "GoldLabel";
                }
            }
            RefreshHeader();
        }

        static void Place(Component c, float x, float y, float w, float h)
        {
            var rt = (RectTransform)c.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
        }

        public void RefreshHeader()
        {
            var s = GameState.Data;
            var cap = Economy.StorageCap(s);
            foreach (var kv in resLabels)
            {
                var v = kv.Key == "gold" ? s.gold : s.resources.TryGetValue(kv.Key, out var r) ? r : 0;
                kv.Value.text = Ui.Short(v);
                kv.Value.color = kv.Key != "gold" && v >= cap ? Pal.BadText : Pal.Text;
            }
        }

        /// Schwebende Reiterleiste als runde Pille: Symbol mittig, Name darunter, aktiver Reiter hervorgehoben.
        void TabBar()
        {
            var bar = Ui.Bottom(Ui.HBox(transform, 4, 0, "TabBar"), TabBarH);
            bar.padding = new RectOffset(24, 24, 14, 18);
            bar.childForceExpandWidth = true;
            bar.childForceExpandHeight = true;
            var back = ShapeView.Create(bar.transform, p =>
            {
                var r = new Rect(12, 4, p.Size.x - 24, p.Size.y - 12);
                p.Panel(new Rect(r.x, r.y + 6, r.width, r.height), new Color(0, 0, 0, 0.4f), 44, Color.clear, 0);
                p.Panel(r, Pal.Hex("15232f"), 44, Pal.GoldA(0.55f), 2);
            }, "Back");
            Ui.Fill(back);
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
                    if (on) p.Panel(new Rect(r.x + 4, r.y, r.width - 8, r.height), Pal.CardHi, 30, Pal.GoldA(0.45f), 2);
                    const float box = 46f;
                    var s = box / 66f;
                    var c = new Vector2(r.width / 2, 6 + box / 2 + 7 * s);
                    Art.TabIcon(p, tab, c, s, on ? Pal.Gold : TabOff);
                }, "Bg");
                Ui.Fill(bg);
                bg.raycastTarget = true;
                var label = Ui.Label(node, t, 19, TabOff, false);
                Ui.Fill(label, 0, 58, 0, 2);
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
            var tTitle = Ui.CardText(info.transform, "", 34);
            var desc = Ui.CardText(info.transform, "", 22);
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
            Ui.Size(Ui.CardText(v.transform, title, 36), -1, 44);
            if (text != "") Ui.Size(Ui.CardText(v.transform, text, 24), -1, 32);
            return v.transform;
        }
    }
}
