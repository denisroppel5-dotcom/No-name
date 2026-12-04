using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Großer gezeichneter Held. Angelegte Rüstung färbt die Teile in der Set-Farbe.
    public static class HeroDoll
    {
        static Vector2 V(float x, float y) => new(x, y);

        public static ShapeView Create(Transform parent) => ShapeView.Create(parent, Paint, "HeroDoll");

        static Color? PieceColor(string slot)
        {
            var it = Items.Equipped(GameState.Data, slot);
            if (it == null) return null;
            return it.set != "" ? Pal.Hex(Json.Obj(Items.Sets[it.set])["color"] as string) : Pal.Hex(Items.RarityColor(it.rarity));
        }

        static Color Rarity(string slot) =>
            Items.Equipped(GameState.Data, slot) is { } it ? Pal.Hex(Items.RarityColor(it.rarity)) : Pal.Gold;

        static void Paint(Painter p)
        {
            var size = p.Size;
            var c = V(size.x / 2, size.y * 0.94f);
            var s = Mathf.Min(size.x / 260f, size.y / 420f);
            var skin = Pal.Hex("f2c29a");
            var tunic = PieceColor("brust") ?? Pal.Hex("3f6fb5");
            var legs = PieceColor("hose") ?? Pal.Hex("6b4a2e");
            var boots = PieceColor("schuhe")?.Dark(0.25f) ?? Pal.Hex("3a2414");
            Art.Ellipse(p, c + V(0, 4 * s), 90 * s, 18 * s, new Color(0, 0, 0, 0.25f));
            Art.Box(p, new Rect(c.x - 38 * s, c.y - 120 * s, 30 * s, 100 * s), legs);
            Art.Box(p, new Rect(c.x + 8 * s, c.y - 120 * s, 30 * s, 100 * s), legs);
            Art.Box(p, new Rect(c.x - 44 * s, c.y - 30 * s, 40 * s, 28 * s), boots);
            Art.Box(p, new Rect(c.x + 4 * s, c.y - 30 * s, 40 * s, 28 * s), boots);
            Art.Poly(p, new[] { c + V(-60, -250) * s, c + V(60, -250) * s, c + V(52, -110) * s, c + V(-52, -110) * s }, tunic);
            if (PieceColor("brust") != null)
                Art.Poly(p, new[] { c + V(-30, -240) * s, c + V(30, -240) * s, c + V(24, -160) * s, c + V(-24, -160) * s }, tunic.Light(0.25f), 3);
            Art.Box(p, new Rect(c.x - 54 * s, c.y - 140 * s, 108 * s, 16 * s), Pal.Hex("5a3a22"), 3);
            Art.Box(p, new Rect(c.x - 10 * s, c.y - 142 * s, 20 * s, 20 * s), Art.GOLD, 3);
            Art.Box(p, new Rect(c.x - 86 * s, c.y - 245 * s, 28 * s, 110 * s), tunic);
            Art.Box(p, new Rect(c.x + 58 * s, c.y - 245 * s, 28 * s, 110 * s), tunic);
            if (PieceColor("schultern") is { } sh)
            {
                Art.Circle(p, c + V(-70, -240) * s, 26 * s, sh);
                Art.Circle(p, c + V(70, -240) * s, 26 * s, sh);
            }
            Art.Circle(p, c + V(-72, -128) * s, 16 * s, skin, 3);
            Art.Circle(p, c + V(72, -128) * s, 16 * s, skin, 3);
            var blade = Items.Equipped(GameState.Data, "waffe") != null ? Rarity("waffe").Light(0.55f) : Pal.Hex("d8dde4");
            Art.Poly(p, new[] { c + V(66, -140) * s, c + V(78, -140) * s, c + V(78, -300) * s, c + V(72, -318) * s, c + V(66, -300) * s }, blade, 3);
            Art.Box(p, new Rect(c.x + 52 * s, c.y - 146 * s, 40 * s, 10 * s), Rarity("waffe"), 3);
            Art.Circle(p, c + V(0, -300) * s, 52 * s, skin);
            p.Circle(c + V(-18, -305) * s, 6 * s, Art.OUT, 12);
            p.Circle(c + V(18, -305) * s, 6 * s, Art.OUT, 12);
            p.Arc(c + V(0, -285) * s, 16 * s, 0.3f, Mathf.PI - 0.3f, 10, Art.OUT, 3);
            if (PieceColor("helm") is { } hc)
            {
                Art.Poly(p, new[] { c + V(-58, -308) * s, c + V(-50, -345) * s, c + V(-26, -366) * s, c + V(0, -372) * s, c + V(26, -366) * s, c + V(50, -345) * s, c + V(58, -308) * s }, hc);
                Art.Box(p, new Rect(c.x - 6 * s, c.y - 318 * s, 12 * s, 30 * s), hc.Dark(0.2f), 3);
            }
            else
                Art.Poly(p, new[] { c + V(-54, -310) * s, c + V(-40, -350) * s, c + V(0, -362) * s, c + V(40, -350) * s, c + V(54, -310) * s, c + V(30, -332) * s, c + V(-20, -330) * s }, Pal.Hex("7a4a1e"));
        }

        /// Kleines Symbol für einen Ausrüstungsplatz.
        public static void SlotIcon(Painter p, string slot, Vector2 c, float s, Color col)
        {
            switch (slot)
            {
                case "helm":
                    Art.Poly(p, new[] { c + V(-24, 16) * s, c + V(-22, -6) * s, c + V(-10, -20) * s, c + V(10, -20) * s, c + V(22, -6) * s, c + V(24, 16) * s }, col, 3);
                    Art.Box(p, new Rect(c.x - 3 * s, c.y - 4 * s, 6 * s, 20 * s), col.Dark(0.3f), 2);
                    break;
                case "schultern":
                    Art.Circle(p, c + V(-14, 0) * s, 13 * s, col, 3);
                    Art.Circle(p, c + V(14, 0) * s, 13 * s, col, 3);
                    break;
                case "brust":
                    Art.Poly(p, new[] { c + V(-22, -20) * s, c + V(22, -20) * s, c + V(16, 22) * s, c + V(-16, 22) * s }, col, 3);
                    break;
                case "waffe":
                    Art.Poly(p, new[] { c + V(-3, 10) * s, c + V(3, 10) * s, c + V(3, -22) * s, c + V(0, -28) * s, c + V(-3, -22) * s }, col.Light(0.4f), 2);
                    Art.Box(p, new Rect(c.x - 12 * s, c.y + 8 * s, 24 * s, 6 * s), col, 2);
                    Art.Box(p, new Rect(c.x - 3 * s, c.y + 14 * s, 6 * s, 12 * s), Pal.Hex("6b4a2e"), 2);
                    break;
                case "hose":
                    Art.Box(p, new Rect(c.x - 18 * s, c.y - 20 * s, 16 * s, 42 * s), col, 3);
                    Art.Box(p, new Rect(c.x + 2 * s, c.y - 20 * s, 16 * s, 42 * s), col, 3);
                    break;
                case "schuhe":
                    Art.Poly(p, new[] { c + V(-12, -20) * s, c + V(4, -20) * s, c + V(4, 6) * s, c + V(22, 10) * s, c + V(22, 20) * s, c + V(-12, 20) * s }, col, 3);
                    break;
            }
        }
    }

    /// Reiter Held: Held mit Ausrüstung, Werte, Rucksack. Tippen auf ein Teil öffnet die Detailkarte.
    public class HeroPage : MonoBehaviour
    {
        static readonly string[] Left = { "helm", "schultern", "brust" };
        static readonly string[] Right = { "waffe", "hose", "schuhe" };
        RectTransform body, sheet;
        bool confirmDismantle;

        public static RectTransform Create(Transform parent)
        {
            var rt = Ui.Node(parent, "HeroPage");
            var page = rt.gameObject.AddComponent<HeroPage>();
            page.Refresh();
            return rt;
        }

        /// Baut die Seite neu (nach Ausrüsten, Leveln, Zerlegen, neuer Beute).
        public void Refresh()
        {
            Close();
            if (body != null) body.gameObject.Kill();
            body = Ui.Fill(Ui.Node(transform, "Body"));
            var s = GameState.Data;

            var v = Ui.Fill(Ui.VBox(body, 10, 16, "Col"));
            var row = Ui.HBox(v.transform, 8, 0, "Row");
            Ui.Size(row, -1, 420);
            SlotColumn(row.transform, Left);
            var doll = Ui.Node(row.transform, "Portrait");
            Ui.Size(doll, 300, -1, 1);
            Ui.Fill(ShapeView.Create(doll, p => Art.Ellipse(p, new Vector2(p.Size.x / 2, p.Size.y - 96), 100, 22, new Color(0, 0, 0, 0.3f)), "Shadow"));
            var knight = Sprites.Image(doll, "unit_portrait", "Knight");
            knight.preserveAspect = true;
            Ui.Fill(knight, 0, 10, 0, 20);
            SlotColumn(row.transform, Right);

            // Werte
            var st = Items.Stats(s);
            var stats = Ui.VBox(v.transform, 4, 16, "Stats");
            Ui.Panel(stats.transform, Pal.Parchment);
            Line(stats.transform, $"Lebenspunkte {st.hp:0}   ·   Angriff {st.atk:0.#}   ·   Verteidigung {st.def:0.#}");
            Line(stats.transform, $"Krit {st.critChance * 100:0.#} %   ·   Gold {Ui.Short(s.gold)}   ·   Erz {Ui.Short(s.resources.TryGetValue("ore", out var ore) ? ore : 0)}");
            var sets = Items.SetCounts(s).Where(kv => kv.Value >= 2).Select(kv => Items.SetName(kv.Key) + ": " + Json.Obj(Items.Sets[kv.Key])["bonus2_text"]).ToList();
            if (sets.Count > 0) Line(stats.transform, "Set-Bonus " + string.Join(", ", sets)).color = Pal.GoodText;

            // Rucksack
            var bag = s.items.Where(i => !Items.IsEquipped(s, i))
                .OrderByDescending(i => Items.RarityIds.IndexOf(i.rarity)).ThenByDescending(i => i.level).ThenBy(i => i.id).ToList();
            var head = Ui.Label(v.transform, $"Rucksack  {s.items.Count} / {(int)DataDB.Num("drops.inventory_max", DataDB.Items)}", 28, Pal.Gold, true, TextAnchor.MiddleLeft);
            Ui.Size(head, -1, 40);
            var content = Ui.Scroll(v.transform, out var sr, 0, 4);
            Ui.Size(sr, -1, -1, -1, 1);
            if (bag.Count == 0)
            {
                var hint = Ui.Label(content.transform, "Noch leer. Beute gibt es im Turm der Wellen:\nalle 5 Wellen eine Boss-Truhe, sonst mit etwas Glück.", 24, Pal.Cream.Dark(0.2f));
                Ui.Size(hint, -1, 90);
            }
            else
            {
                var grid = Ui.Node(content.transform, "Grid").gameObject.AddComponent<GridLayoutGroup>();
                grid.cellSize = new Vector2(122, 122);
                grid.spacing = new Vector2(12, 12);
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.constraintCount = 5;
                grid.childAlignment = TextAnchor.UpperCenter;
                var rows = (bag.Count + 4) / 5;
                Ui.Size(grid, -1, rows * 134);
                foreach (var it in bag) ItemCell(grid.transform, it);
            }
        }

        static Text Line(Transform parent, string text)
        {
            var t = Ui.CardText(parent, text, 23);
            Ui.Size(t, -1, 30);
            return t;
        }

        void SlotColumn(Transform parent, string[] slots)
        {
            var col = Ui.VBox(parent, 14, 0, "Slots");
            col.childAlignment = TextAnchor.MiddleCenter;
            col.childForceExpandWidth = false;
            Ui.Size(col, 128, -1);
            foreach (var slot in slots)
            {
                var it = Items.Equipped(GameState.Data, slot);
                var cell = Ui.Node(col.transform, "Slot:" + slot);
                Ui.Size(cell, 124, 124);
                if (it != null) Cell(cell, it, () => Open(it));
                else
                {
                    Ui.Panel(cell, Pal.Card, Pal.GoldA(0.35f), 2, 16);
                    if (!PaintedIcon(cell, slot, "common", -10, 0.45f))
                        Ui.Fill(ShapeView.Create(cell, p => HeroDoll.SlotIcon(p, slot, p.Size / 2 + new Vector2(0, -10), 1.2f, Pal.Cream.Dark(0.55f)), "Icon"));
                    Ui.Fill(Ui.Label(cell, Items.SlotName(slot), 20, Pal.Cream.Dark(0.3f), true, TextAnchor.LowerCenter), 0, 0, 0, 6);
                }
            }
        }

        void ItemCell(Transform parent, Item it)
        {
            var cell = Ui.Node(parent, "Item:" + it.id);
            Cell(cell, it, () => Open(it));
        }

        /// Kästchen mit Seltenheitsrahmen, Symbol und Stufe.
        static void Cell(RectTransform cell, Item it, Action onTap)
        {
            var rc = Pal.Hex(Items.RarityColor(it.rarity));
            var bg = Ui.Panel(cell, rc.Dark(0.65f), rc, 6, 14);
            bg.raycastTarget = true;
            if (!PaintedIcon(cell, it.slot, it.rarity, -8, 1f))
                Ui.Fill(ShapeView.Create(cell, p => HeroDoll.SlotIcon(p, it.slot, p.Size / 2 + new Vector2(0, -8), 1.3f,
                    it.set != "" ? Pal.Hex(Json.Obj(Items.Sets[it.set])["color"] as string) : rc), "Icon"));
            Ui.Fill(Ui.Label(cell, "St. " + it.level, 20, Pal.Cream, true, TextAnchor.LowerCenter), 0, 0, 0, 6);
            var b = cell.gameObject.AddComponent<Button>();
            b.targetGraphic = bg;
            b.onClick.AddListener(() => onTap());
        }

        /// Gemalte Symbole (Fantasy RPG Icons 2, CC0) für Helm und Waffe; andere Plätze bleiben gezeichnet.
        static bool PaintedIcon(RectTransform cell, string slot, string rarity, float dy, float alpha)
        {
            var fine = rarity != "common";
            var sprite = slot switch
            {
                "helm" => fine ? "rpg_helmetgold" : "rpg_helmetleather",
                "waffe" => fine ? "rpg_magicsword" : "rpg_sword2",
                _ => null
            };
            if (sprite == null) return false;
            var img = Sprites.Image(cell, sprite, "Icon");
            img.preserveAspect = true;
            img.color = new Color(1, 1, 1, alpha);
            var rt = (RectTransform)img.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(76, 76);
            rt.anchoredPosition = new Vector2(0, -dy);
            return true;
        }

        // ---------- Detailkarte ----------

        public void Open(Item it)
        {
            if (sheet != null) sheet.gameObject.Kill();
            confirmDismantle = false;
            var s = GameState.Data;
            sheet = Ui.Fill(Ui.Node(transform, "Sheet"));
            var dim = sheet.gameObject.AddComponent<Image>();
            dim.color = new Color(0, 0, 0, 0.5f);
            var close = sheet.gameObject.AddComponent<Button>();
            close.transition = Selectable.Transition.None;
            close.onClick.AddListener(Close);

            var card = Ui.VBox(sheet, 8, 24, "Card");
            Ui.Bottom(card, 640);
            card.childAlignment = TextAnchor.UpperCenter;
            var rc = Pal.Hex(Items.RarityColor(it.rarity));
            var panel = Ui.Panel(card.transform, Pal.Parchment, rc, 8, 20);
            panel.raycastTarget = true;
            panel.gameObject.AddComponent<Button>().transition = Selectable.Transition.None; // Tippen auf die Karte schließt nicht

            var title = Ui.Label(card.transform, Items.Name(it), 38, rc.Light(0.15f));
            Ui.Size(title, -1, 50);
            var max = Items.RarityMaxLevel(it);
            Ui.Size(Ui.CardText(card.transform, $"{Items.RarityName(it.rarity)}   ·   {Items.SlotName(it.slot)}   ·   Stufe {it.level} / {max}", 24), -1, 32);
            if (it.set != "")
            {
                var have = Items.SetCounts(s).TryGetValue(it.set, out var n) ? n : 0;
                var t = Ui.CardText(card.transform, $"Set {Items.SetName(it.set)} ({have}/2 angelegt): 2 Teile {Json.Obj(Items.Sets[it.set])["bonus2_text"]}", 22);
                t.color = have >= 2 ? Pal.GoodText : Pal.Text;
                Ui.Size(t, -1, 30);
            }

            // Werte mit Vergleich zum angelegten Teil
            var cur = Items.Equipped(s, it.slot);
            var mine = Items.AllStats(it);
            var other = cur != null && cur != it ? Items.AllStats(cur) : null;
            var keys = mine.Keys.Union(other?.Keys ?? Enumerable.Empty<string>()).ToList();
            var statsBox = Ui.VBox(card.transform, 2, 0, "Stats");
            Ui.Size(statsBox, -1, 200, -1, 1);
            foreach (var k in keys)
            {
                var have = mine.TryGetValue(k, out var a) ? a : 0;
                var line = have != 0 ? Items.StatText(k, have) : "– " + Items.StatName(k);
                var tx = Ui.CardText(statsBox.transform, line, 24);
                Ui.Size(tx, -1, 30);
                if (other != null)
                {
                    var diff = have - (other.TryGetValue(k, out var b) ? b : 0);
                    if (Math.Abs(diff) >= 0.05)
                    {
                        tx.supportRichText = true;
                        tx.text = line + $"  <color=#{(diff > 0 ? "8fdc76" : "ff8a75")}>({(diff > 0 ? "+" : "")}{diff:0.#})</color>";
                    }
                }
            }
            if (other != null) Ui.Size(Ui.CardText(statsBox.transform, "(Vergleich mit angelegtem Teil)", 18), -1, 24);

            // Knöpfe
            var row = Ui.HBox(card.transform, 14, 0, "Buttons");
            row.childForceExpandHeight = false;
            Ui.Size(row, -1, 96, -1, 0);
            var equipped = Items.IsEquipped(s, it);
            Ui.Button(row.transform, equipped ? "Ablegen" : "Anlegen", Pal.Green, new Vector2(200, 90), 28, () =>
            {
                if (equipped) Items.Unequip(s, it.slot);
                else Items.Equip(s, it);
                Changed();
            }).name = "Btn:equip";
            var (g, o) = Items.LevelCost(it);
            var lv = Ui.Button(row.transform, $"Leveln\n{Ui.Short(g)} G · {o:0} Erz", Pal.Leather, new Vector2(220, 90), 24, () =>
            {
                if (Items.LevelUp(s, it))
                {
                    Changed();
                    Open(it);
                }
            });
            lv.name = "Btn:level";
            var check = Items.CanLevel(s, it);
            lv.interactable = check.ok;
            var (dg, dor) = Items.DismantleValue(it);
            Button dis = null;
            dis = Ui.Button(row.transform, $"Zerlegen\n+{dor:0} Erz" + (dg > 0 ? $" +{Ui.Short(dg)} G" : ""), Pal.Red, new Vector2(220, 90), 24, () =>
            {
                if (!confirmDismantle)
                {
                    confirmDismantle = true;
                    Ui.SetText(dis, "Wirklich\nzerlegen?");
                    return;
                }
                Items.Dismantle(s, it);
                Changed();
            });
            dis.name = "Btn:dismantle";
            var reason = Ui.Label(card.transform, check.ok ? "" : check.reason, 22, Pal.BadText, false);
            Ui.Size(reason, -1, 30);
        }

        public void Close()
        {
            if (sheet != null) sheet.gameObject.Kill();
            sheet = null;
        }

        void Changed()
        {
            SaveSystem.Save();
            Refresh();
            if (Game.Instance != null && Game.Instance.Home != null) Game.Instance.Home.RefreshHeader();
        }
    }
}
