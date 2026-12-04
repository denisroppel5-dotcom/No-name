using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Symbole (Ressource, Gebäude, Reiter) als kleine Zeichenflächen.
    public static class Icons
    {
        public static ShapeView Create(Transform parent, string kind, string id, float size, System.Func<Color> color = null)
        {
            var s = ShapeView.Create(parent, p =>
            {
                var c = p.Size / 2;
                var m = Mathf.Min(p.Size.x, p.Size.y);
                switch (kind)
                {
                    case "res": Art.ResourceIcon(p, id, c, m * 0.38f); break;
                    case "building": Art.BuildingIcon(p, id, c, m); break;
                    case "tab": Art.TabIcon(p, id, c, m / 64f, color?.Invoke() ?? Pal.Parchment); break;
                }
            }, "Icon:" + id);
            if (size > 0) Ui.Size(s, size, size);
            return s;
        }
    }

    /// Reiter Base: Ressourcenleiste, gezeichnete Burg, Details mit "Verbessern", Gebäude-Reiter unten.
    public class BasePage : MonoBehaviour
    {
        CastleView castle;
        readonly Dictionary<string, Text> resLabels = new();
        readonly Dictionary<string, ShapeView> tabs = new();
        string selected = "rathaus";
        Text title, info, prod, reason;
        Transform costBox;
        Button upgrade;
        float timer;

        public IEnumerable<string> BuildingTabs => tabs.Keys;
        public string Selected => selected;
        public Button UpgradeButton => upgrade;

        public static BasePage Create(Transform parent)
        {
            var rt = Ui.Node(parent, "BasePage");
            var page = rt.gameObject.AddComponent<BasePage>();
            page.Build();
            return page;
        }

        void Build()
        {
            var v = Ui.Fill(Ui.VBox(transform, 0));
            // Rohstoffe stehen jetzt oben in der Kopfzeile
            castle = CastleView.Create(v.transform);
            Ui.Size(castle, -1, 380, -1, 1);
            castle.BuildingTapped += SelectBuilding;
            DetailPanel(v.transform);
            TabBar(v.transform);
            SelectBuilding(selected);
        }

        void Update()
        {
            timer += Time.unscaledDeltaTime;
            if (timer >= 1f)
            {
                timer = 0;
                Refresh();
            }
        }

        public void SelectBuilding(string id)
        {
            selected = id;
            castle.selected = id;
            foreach (var t in tabs.Values) t.Redraw();
            Refresh();
        }

        public void PressUpgrade()
        {
            if (Economy.Upgrade(GameState.Data, selected)) SaveSystem.Save();
            Refresh();
        }

        void ResourceBar(Transform parent)
        {
            var bar = Ui.HBox(parent, 6, 8, "Resources");
            bar.childForceExpandWidth = true;
            Ui.Panel(bar.transform, Pal.WoodDark, null, 0, 0);
            Ui.Size(bar, -1, 64, -1, 0);
            foreach (var res in new[] { "food", "wood", "stone", "ore", "gold" })
            {
                var chip = Ui.HBox(bar.transform, 4, 0, "Chip:" + res);
                chip.childForceExpandWidth = false;
                Icons.Create(chip.transform, "res", res, 40);
                var l = Ui.Label(chip.transform, "0", 24, null, true, TextAnchor.MiddleLeft);
                Ui.Size(l, 80, 40);
                resLabels[res] = l;
            }
        }

        void DetailPanel(Transform parent)
        {
            var box = Ui.VBox(parent, 4, 22, "Detail");
            Ui.Size(box, -1, -1, -1, 0);
            Ui.Panel(box.transform, Pal.Parchment);
            title = Ui.CardText(box.transform, "", 34);
            info = Ui.CardText(box.transform, "", 20);
            prod = Ui.CardText(box.transform, "", 22);
            var row = Ui.HBox(box.transform, 12, 0, "Row");
            row.childForceExpandHeight = false;
            var cost = Ui.HBox(row.transform, 8, 0, "Cost");
            cost.childForceExpandWidth = false;
            cost.childAlignment = TextAnchor.MiddleLeft;
            Ui.Size(cost, -1, 40, 1);
            costBox = cost.transform;
            upgrade = Ui.Button(row.transform, "Verbessern", Pal.Green, new Vector2(240, 80), 32, PressUpgrade);
            reason = Ui.CardText(box.transform, "", 20);
            reason.color = Pal.BadText;
        }

        void TabBar(Transform parent)
        {
            var root = Ui.Node(parent, "BuildingTabs");
            Ui.Size(root, -1, 122);
            var sr = root.gameObject.AddComponent<ScrollRect>();
            sr.vertical = false;
            sr.movementType = ScrollRect.MovementType.Clamped;
            root.gameObject.AddComponent<Image>().color = Color.clear;
            var vp = Ui.Fill(Ui.Node(root, "Viewport"));
            vp.gameObject.AddComponent<RectMask2D>();
            var h = Ui.HBox(vp, 6, 4, "Row");
            h.childForceExpandHeight = false;
            var hrt = (RectTransform)h.transform;
            hrt.anchorMin = new Vector2(0, 0);
            hrt.anchorMax = new Vector2(0, 1);
            hrt.pivot = new Vector2(0, 0.5f);
            hrt.offsetMin = hrt.offsetMax = Vector2.zero;
            h.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.viewport = vp;
            sr.content = hrt;
            foreach (var id in Economy.Order)
            {
                var bid = id;
                var tile = Ui.Node(h.transform, "Tab:" + id);
                Ui.Size(tile, 112, 112);
                Ui.Fill(ShapeView.Create(tile, p => p.Panel(new Rect(2, 2, p.Size.x - 4, p.Size.y - 4), Pal.Card, 18, Pal.GoldA(0.3f), 2), "Card"));
                ShapeView bg = null;
                bg = ShapeView.Create(tile, p =>
                {
                    if (selected == bid) p.Panel(new Rect(2, 2, p.Size.x - 4, p.Size.y - 4), Pal.GoldA(0.18f), 18, Pal.Gold, 3);
                }, "Bg");
                Ui.Fill(bg);
                bg.raycastTarget = true;
                var btn = tile.gameObject.AddComponent<Button>();
                btn.targetGraphic = bg;
                btn.onClick.AddListener(() => SelectBuilding(bid));
                var pic = Sprites.Image(tile, CastleView.Look[id].sprite, "Icon:" + id);
                pic.preserveAspect = true;
                Ui.Fill(pic, 6, 0, 6, 22);
                var l = Ui.Label(tile, Economy.Name(id), 17);
                Ui.Bottom(l, 28);
                tabs[id] = bg;
            }
        }

        public void Refresh()
        {
            var s = GameState.Data;
            Economy.Tick(s, Economy.Now());
            var cap = Economy.StorageCap(s);
            foreach (var kv in resLabels)
            {
                var val = kv.Key == "gold" ? s.gold : s.resources.TryGetValue(kv.Key, out var r) ? r : 0;
                kv.Value.text = Ui.Short(val);
                kv.Value.color = kv.Key != "gold" && val >= cap ? Pal.Hex("ff9a7a") : Pal.Cream;
            }
            var id = selected;
            var lvl = Economy.Level(s, id);
            title.text = Economy.Name(id) + " – Stufe " + lvl;
            info.text = Economy.Info(id);
            var now = Economy.ProductionPerHour(id, lvl);
            var nxt = Economy.ProductionPerHour(id, lvl + 1);
            if (id == "rathaus") prod.text = "Lager: " + cap + " pro Rohstoff";
            else if (Economy.Building(id).ContainsKey("defense")) prod.text = "Verteidigung der Burg: " + Economy.Defense(s);
            else if (nxt.Count > 0)
            {
                foreach (var kv in nxt)
                {
                    now.TryGetValue(kv.Key, out var cur);
                    prod.text = Economy.ResNames[kv.Key] + " pro Stunde: " + Mathf.RoundToInt((float)cur) + " > " + Mathf.RoundToInt((float)kv.Value);
                    break;
                }
            }
            else prod.text = "";
            for (var i = costBox.childCount - 1; i >= 0; i--) costBox.GetChild(i).gameObject.Kill();
            var check = Economy.CanUpgrade(s, id);
            if (lvl < Economy.MaxLevel)
                foreach (var kv in Economy.UpgradeCost(id, lvl + 1))
                {
                    Icons.Create(costBox, "res", kv.Key, 32);
                    var l = Ui.CardText(costBox, Ui.Short(kv.Value), 22);
                    l.horizontalOverflow = HorizontalWrapMode.Overflow;
                    Ui.Size(l, 60, 32);
                    if ((s.resources.TryGetValue(kv.Key, out var have) ? have : 0) < kv.Value) l.color = Pal.BadText;
                }
            Ui.SetText(upgrade, lvl == 0 ? "Bauen" : "Verbessern");
            upgrade.interactable = check.ok;
            reason.text = check.reason;
            castle.Refresh();
        }
    }
}
