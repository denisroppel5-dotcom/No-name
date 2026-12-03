using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Großer gezeichneter Held (Platzhalter-Ritter).
    public static class HeroDoll
    {
        static Vector2 V(float x, float y) => new(x, y);

        public static ShapeView Create(Transform parent) => ShapeView.Create(parent, Paint, "HeroDoll");

        static void Paint(Painter p)
        {
            var size = p.Size;
            var c = V(size.x / 2, size.y * 0.92f);
            var s = Mathf.Min(size.x / 260f, size.y / 420f);
            var skin = Pal.Hex("f2c29a");
            var tunic = Pal.Hex("3f6fb5");
            Art.Ellipse(p, c + V(0, 4 * s), 90 * s, 18 * s, new Color(0, 0, 0, 0.25f));
            Art.Box(p, new Rect(c.x - 38 * s, c.y - 120 * s, 30 * s, 100 * s), Pal.Hex("6b4a2e"));
            Art.Box(p, new Rect(c.x + 8 * s, c.y - 120 * s, 30 * s, 100 * s), Pal.Hex("6b4a2e"));
            Art.Box(p, new Rect(c.x - 44 * s, c.y - 26 * s, 40 * s, 24 * s), Pal.Hex("3a2414"));
            Art.Box(p, new Rect(c.x + 4 * s, c.y - 26 * s, 40 * s, 24 * s), Pal.Hex("3a2414"));
            Art.Poly(p, new[] { c + V(-60, -250) * s, c + V(60, -250) * s, c + V(52, -110) * s, c + V(-52, -110) * s }, tunic);
            Art.Box(p, new Rect(c.x - 54 * s, c.y - 140 * s, 108 * s, 16 * s), Pal.Hex("5a3a22"), 3);
            Art.Box(p, new Rect(c.x - 10 * s, c.y - 142 * s, 20 * s, 20 * s), Art.GOLD, 3);
            Art.Box(p, new Rect(c.x - 86 * s, c.y - 245 * s, 28 * s, 110 * s), tunic);
            Art.Box(p, new Rect(c.x + 58 * s, c.y - 245 * s, 28 * s, 110 * s), tunic);
            Art.Circle(p, c + V(-72, -128) * s, 16 * s, skin, 3);
            Art.Circle(p, c + V(72, -128) * s, 16 * s, skin, 3);
            Art.Poly(p, new[] { c + V(66, -140) * s, c + V(78, -140) * s, c + V(78, -300) * s, c + V(72, -318) * s, c + V(66, -300) * s }, Pal.Hex("d8dde4"), 3);
            Art.Box(p, new Rect(c.x + 52 * s, c.y - 146 * s, 40 * s, 10 * s), Art.GOLD, 3);
            Art.Circle(p, c + V(0, -300) * s, 52 * s, skin);
            p.Circle(c + V(-18, -305) * s, 6 * s, Art.OUT, 12);
            p.Circle(c + V(18, -305) * s, 6 * s, Art.OUT, 12);
            p.Arc(c + V(0, -285) * s, 16 * s, 0.3f, Mathf.PI - 0.3f, 10, Art.OUT, 3);
            Art.Poly(p, new[] { c + V(-54, -310) * s, c + V(-40, -350) * s, c + V(0, -362) * s, c + V(40, -350) * s, c + V(54, -310) * s, c + V(30, -332) * s, c + V(-20, -330) * s }, Pal.Hex("7a4a1e"));
        }
    }

    /// Reiter Held: der Held groß in der Mitte, Ausrüstungsplätze links und rechts, Werte darunter.
    public static class HeroPage
    {
        static readonly string[] Left = { "Helm", "Schultern", "Brust" };
        static readonly string[] Right = { "Waffe", "Hose", "Schuhe" };

        public static RectTransform Create(Transform parent)
        {
            var v = Ui.VBox(parent, 12, 20, "HeroPage");
            var row = Ui.HBox(v.transform, 8, 0, "Row");
            Ui.Size(row, -1, 600, -1, 1);
            SlotColumn(row.transform, Left);
            var doll = HeroDoll.Create(row.transform);
            Ui.Size(doll, 260, -1, 1);
            SlotColumn(row.transform, Right);
            var stats = Ui.VBox(v.transform, 10, 24, "Stats");
            Ui.Panel(stats.transform, Pal.Parchment);
            var hp = (int)DataDB.Num("hero.base_hp");
            var atk = (int)DataDB.Num("weapons.sword.attack");
            var crit = Mathf.RoundToInt((float)DataDB.Num("hero.crit_chance") * 100);
            Ui.Ink(stats.transform, $"Lebenspunkte {hp}   ·   Angriff {atk}   ·   Krit {crit} %", 24);
            var art = Ui.HBox(stats.transform, 14, 0, "Artifacts");
            art.childForceExpandHeight = false;
            var l = Ui.Ink(art.transform, "Artefakte:", 24);
            l.horizontalOverflow = HorizontalWrapMode.Overflow;
            Ui.Size(l, 130, 70);
            for (var i = 0; i < 3; i++) SlotBox(art.transform, "", 70);
            return (RectTransform)v.transform;
        }

        static void SlotColumn(Transform parent, string[] names)
        {
            var col = Ui.VBox(parent, 14, 0, "Slots");
            col.childAlignment = TextAnchor.MiddleCenter;
            col.childForceExpandWidth = false;
            Ui.Size(col, 130, -1);
            foreach (var n in names) SlotBox(col.transform, n, 130);
        }

        static void SlotBox(Transform parent, string label, float s)
        {
            var box = Ui.Node(parent, "Slot:" + label);
            Ui.Size(box, s, s);
            Ui.Panel(box, Pal.WoodDark, Pal.Gold.Dark(0.4f), 4, 12);
            if (label != "") Ui.Fill(Ui.Label(box, label + "\nleer", 20, Pal.Cream.Dark(0.3f)));
        }
    }
}
