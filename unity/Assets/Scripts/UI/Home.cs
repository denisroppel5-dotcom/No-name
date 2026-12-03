using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Hauptbildschirm im Mittelalter-Look: Kopfzeile, Seite, Reiter unten (Held · Reisen · Base · Fortschritt).
    public class Home : MonoBehaviour
    {
        public static readonly string[] Tabs = { "Held", "Reisen", "Base", "Fortschritt" };
        const float TabBarH = 104f;
        const float HeaderH = 96f;

        readonly Dictionary<string, GameObject> pages = new();
        readonly Dictionary<string, ShapeView> tabViews = new();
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
            if (title != null) title.text = t;
            if (t == "Base") pages[t].GetComponentInChildren<BasePage>().Refresh();
            if (t == "Held") pages[t].GetComponentInChildren<HeroPage>().Refresh();
        }

        void Header()
        {
            var bar = Ui.Top(Ui.Node(transform, "Header"), HeaderH);
            ShapeView.Create(bar, p =>
            {
                p.Rect(new Rect(Vector2.zero, p.Size), Pal.WoodDark);
                p.Rect(new Rect(0, p.Size.y - 6, p.Size.x, 6), Pal.Gold.Dark(0.35f));
            });
            Ui.Fill(bar.GetChild(0).GetComponent<RectTransform>());
            title = Ui.Fill(Ui.Label(bar, "", 44, Pal.Gold));
            goldLabel = Ui.Fill(Ui.Label(bar, "", 26, Pal.Cream, true, TextAnchor.MiddleRight), 0, 0, 24, 0);
            goldLabel.name = "GoldLabel";
            RefreshHeader();
        }

        public void RefreshHeader() => goldLabel.text = "Gold: " + (long)GameState.Data.gold;

        void TabBar()
        {
            var bar = Ui.Bottom(Ui.HBox(transform, 0, 0, "TabBar"), TabBarH);
            bar.childForceExpandWidth = true;
            foreach (var t in Tabs)
            {
                var tab = t;
                var node = Ui.Node(bar.transform, "Tab:" + t);
                var bg = ShapeView.Create(node, p =>
                {
                    var on = current == tab;
                    var r = new Rect(Vector2.zero, p.Size);
                    p.Rect(r, on ? Pal.Leather : Pal.WoodDark);
                    p.Rect(new Rect(0, 0, r.width, on ? 8 : 4), on ? Pal.Gold : Pal.Gold.Dark(0.5f));
                    p.Rect(new Rect(0, 0, 2, r.height), Pal.Gold.Dark(0.5f));
                    p.Rect(new Rect(r.width - 2, 0, 2, r.height), Pal.Gold.Dark(0.5f));
                    // Symbol (unten Platz für den Home-Balken des iPhones)
                    Art.TabIcon(p, tab, new Vector2(r.width / 2, (r.height - 22) / 2 + 4), Mathf.Min(r.width, r.height - 22) / 64f,
                        on ? Pal.Gold : Pal.Parchment.Dark(0.35f));
                }, "Bg");
                Ui.Fill(bg);
                bg.raycastTarget = true;
                var b = node.gameObject.AddComponent<Button>();
                b.targetGraphic = bg;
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
