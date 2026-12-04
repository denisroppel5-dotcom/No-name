using System.Collections.Generic;
using UnityEngine;

namespace NoName
{
    /// Farben der Mittelalter-Palette.
    public static class Pal
    {
        public static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString("#" + h, out var c);
            return c;
        }

        public static Color Dark(this Color c, float a) => new(c.r * (1 - a), c.g * (1 - a), c.b * (1 - a), c.a);
        public static Color Light(this Color c, float a) => new(c.r + (1 - c.r) * a, c.g + (1 - c.g) * a, c.b + (1 - c.b) * a, c.a);

        public static readonly Color Outline = new(0.16f, 0.09f, 0.04f);
        public static readonly Color WoodDark = Hex("3d2614");
        public static readonly Color Wood = Hex("5a3a22");
        public static readonly Color Leather = Hex("7a4a2a");
        public static readonly Color Parchment = Hex("f1deb4");
        public static readonly Color Ink = Hex("2a1a0e");
        public static readonly Color Gold = Hex("e8b33a");
        public static readonly Color Cream = Hex("fff3d6");
        public static readonly Color Iron = Hex("8a8f99");
        public static readonly Color Green = Hex("4f7a2e");
        public static readonly Color Red = Hex("8e2b1e");

        // Nachtblau-Gold-Stil
        public static readonly Color Navy = Hex("101b25");
        public static readonly Color NavyTop = Hex("1a2d3d");
        public static readonly Color Card = Hex("1b2a37");
        public static readonly Color CardHi = Hex("24384a");
        public static readonly Color Text = Hex("f3ecdc");
        public static readonly Color Muted = Hex("9fb1c1");
        public static readonly Color GoodText = Hex("8fdc76");
        public static readonly Color BadText = Hex("ff8a75");
        public static Color GoldA(float a) => new(Gold.r, Gold.g, Gold.b, a);
    }

    /// Gezeichnete Comic-Grafiken (Platzhalter bis echte Bilder kommen). Alles mit dickem dunklem Umriss.
    public static class Art
    {
        public static readonly Color OUT = Pal.Hex("2a1a0e");
        public static readonly Color STONE = Pal.Hex("b8b0a0");
        public static readonly Color STONE_D = Pal.Hex("8e8676");
        public static readonly Color ROOF = Pal.Hex("b5452f");
        public static readonly Color WOODC = Pal.Hex("8a5a32");
        public static readonly Color GRASS = Pal.Hex("6fae45");
        public static readonly Color GOLD = Pal.Hex("e8b33a");
        static readonly Color RED = Pal.Hex("c0392b");

        static Vector2 V(float x, float y) => new(x, y);

        public static void Poly(Painter p, Vector2[] pts, Color fill, float w = 4f)
        {
            p.Polygon(pts, fill);
            var closed = new List<Vector2>(pts) { pts[0] };
            p.Polyline(closed, OUT, w);
        }

        public static void Box(Painter p, Rect r, Color fill, float w = 4f) =>
            Poly(p, new[] { r.min, V(r.xMax, r.yMin), r.max, V(r.xMin, r.yMax) }, fill, w);

        public static void Circle(Painter p, Vector2 c, float rad, Color fill, float w = 4f)
        {
            p.Circle(c, rad, fill);
            p.Arc(c, rad, 0, Mathf.PI * 2, 32, OUT, w);
        }

        public static void Ellipse(Painter p, Vector2 c, float rx, float ry, Color fill)
        {
            var pts = new Vector2[24];
            for (var i = 0; i < 24; i++)
            {
                var a = Mathf.PI * 2 * i / 24f;
                pts[i] = c + V(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry);
            }
            p.Polygon(pts, fill);
        }

        public static void Crenels(Painter p, float x0, float x1, float y, float h, Color fill)
        {
            var n = Mathf.Max((int)((x1 - x0) / (h * 1.6f)), 2);
            var step = (x1 - x0) / n;
            for (var i = 0; i < n; i++)
                if (i % 2 == 0) Box(p, new Rect(x0 + i * step, y - h, step, h), fill, 3f);
        }

        public static void Flag(Painter p, Vector2 b, float s, Color? col = null)
        {
            p.Line(b, b + V(0, -40 * s), OUT, 4f * s);
            Poly(p, new[] { b + V(0, -40 * s), b + V(28 * s, -32 * s), b + V(0, -24 * s) }, col ?? RED, 3f);
        }

        /// Turm mit Zinnen oder spitzem Dach.
        public static void Tower(Painter p, Vector2 c, float s, bool roof = true)
        {
            var w = 50f * s;
            var h = 110f * s;
            Box(p, new Rect(c.x - w / 2, c.y - h, w, h), STONE);
            for (var i = 0; i < 3; i++)
                p.Line(V(c.x - w / 2, c.y - h + (i + 1) * h / 4), V(c.x + w / 2, c.y - h + (i + 1) * h / 4), STONE_D, 2f);
            Box(p, new Rect(c.x - 7 * s, c.y - h * 0.65f, 14 * s, 22 * s), OUT, 2f);
            if (roof)
            {
                Poly(p, new[] { V(c.x - w / 2 - 8 * s, c.y - h), V(c.x, c.y - h - 55 * s), V(c.x + w / 2 + 8 * s, c.y - h) }, ROOF);
                Flag(p, V(c.x, c.y - h - 55 * s), s * 0.8f);
            }
            else Crenels(p, c.x - w / 2, c.x + w / 2, c.y - h, 12 * s, STONE);
        }

        public static void Tree(Painter p, Vector2 c, float s, Color? col = null)
        {
            Box(p, new Rect(c.x - 5 * s, c.y - 20 * s, 10 * s, 20 * s), WOODC, 3f);
            Circle(p, c + V(0, -34 * s), 22 * s, col ?? Pal.Hex("3f8a3a"), 3f);
        }

        // --- Gebäude der Burg ---

        public static void Building(Painter p, string id, Vector2 c, float s)
        {
            switch (id)
            {
                case "rathaus":
                    Box(p, new Rect(c.x - 70 * s, c.y - 90 * s, 140 * s, 90 * s), STONE);
                    Crenels(p, c.x - 70 * s, c.x + 70 * s, c.y - 90 * s, 14 * s, STONE);
                    Tower(p, c + V(-70 * s, 0), s * 0.9f);
                    Tower(p, c + V(70 * s, 0), s * 0.9f);
                    Poly(p, new[] { c + V(-20 * s, 0), c + V(-20 * s, -40 * s), c + V(0, -55 * s), c + V(20 * s, -40 * s), c + V(20 * s, 0) }, WOODC);
                    Flag(p, c + V(0, -90 * s - 14 * s), s * 1.2f, GOLD);
                    break;
                case "farm":
                    for (var i = 0; i < 3; i++)
                    {
                        var r = new Rect(c.x - 75 * s + i * 52 * s, c.y - 30 * s, 46 * s, 30 * s);
                        Box(p, r, Pal.Hex("d9b340"), 3f);
                        for (var k = 0; k < 4; k++)
                            p.Line(V(r.x + 6 * s + k * 11 * s, r.yMax - 4 * s), V(r.x + 6 * s + k * 11 * s, r.y + 6 * s), Pal.Hex("a8842a"), 2f);
                    }
                    Box(p, new Rect(c.x - 30 * s, c.y - 80 * s, 60 * s, 45 * s), Pal.Hex("b5452f"));
                    Poly(p, new[] { c + V(-38 * s, -80 * s), c + V(0, -108 * s), c + V(38 * s, -80 * s) }, Pal.Hex("7a2e20"));
                    break;
                case "saegewerk":
                    Box(p, new Rect(c.x - 45 * s, c.y - 55 * s, 90 * s, 55 * s), WOODC);
                    Poly(p, new[] { c + V(-55 * s, -55 * s), c + V(0, -85 * s), c + V(55 * s, -55 * s) }, Pal.Hex("6b4226"));
                    for (var i = 0; i < 3; i++) Circle(p, c + V(50 * s, -8 * s - i * 14 * s), 8 * s, Pal.Hex("c49a6c"), 2f);
                    Circle(p, c + V(-50 * s, -40 * s), 18 * s, Pal.Hex("cfd3da"), 3f);
                    break;
                case "steinbruch":
                    foreach (var o in new[] { V(-40, 0), V(0, -8), V(36, 2), V(-15, -40), V(22, -36) })
                        Poly(p, new[] { c + (o + V(-22, 0)) * s, c + (o + V(-12, -26)) * s, c + (o + V(14, -30)) * s, c + (o + V(24, 0)) * s }, STONE);
                    p.Line(c + V(50, -60) * s, c + V(20, -20) * s, WOODC, 6 * s);
                    p.Line(c + V(40, -66) * s, c + V(62, -52) * s, Pal.Hex("707a85"), 7 * s);
                    break;
                case "mine":
                    Poly(p, new[] { c + V(-80, 0) * s, c + V(-40, -80) * s, c + V(30, -95) * s, c + V(80, 0) * s }, Pal.Hex("8a7a66"));
                    Poly(p, new[] { c + V(-22, 0) * s, c + V(-22, -40) * s, c + V(0, -55) * s, c + V(22, -40) * s, c + V(22, 0) * s }, Pal.Hex("1e140b"));
                    Box(p, new Rect(c.x - 26 * s, c.y - 46 * s, 52 * s, 8 * s), WOODC, 3f);
                    Box(p, new Rect(c.x + 30 * s, c.y - 22 * s, 34 * s, 20 * s), Pal.Hex("707a85"), 3f);
                    Circle(p, c + V(40, 0) * s, 6 * s, OUT, 1f);
                    Circle(p, c + V(56, 0) * s, 6 * s, OUT, 1f);
                    break;
                case "markt":
                    Box(p, new Rect(c.x - 55 * s, c.y - 40 * s, 110 * s, 40 * s), WOODC);
                    for (var i = 0; i < 5; i++)
                    {
                        var col = i % 2 == 0 ? RED : Pal.Hex("f1deb4");
                        Poly(p, new[] { c + V(-60 + i * 24, -40) * s, c + V(-60 + i * 24, -70) * s, c + V(-36 + i * 24, -70) * s, c + V(-36 + i * 24, -40) * s }, col, 3f);
                    }
                    Circle(p, c + V(-25, -50) * s, 9 * s, GOLD, 2f);
                    Circle(p, c + V(20, -50) * s, 9 * s, Pal.Hex("e07b39"), 2f);
                    break;
                case "mauer":
                    Box(p, new Rect(c.x - 90 * s, c.y - 45 * s, 180 * s, 45 * s), STONE);
                    Crenels(p, c.x - 90 * s, c.x + 90 * s, c.y - 45 * s, 14 * s, STONE);
                    p.Line(V(c.x - 90 * s, c.y - 15 * s), V(c.x + 90 * s, c.y - 15 * s), STONE_D, 2f);
                    break;
                case "wachturm":
                    Tower(p, c, s, false);
                    Flag(p, c + V(0, -110 * s - 12 * s), s);
                    break;
            }
        }

        static readonly Dictionary<string, float> IconScale = new()
        {
            ["rathaus"] = 0.3f, ["farm"] = 0.42f, ["saegewerk"] = 0.45f, ["steinbruch"] = 0.6f,
            ["mine"] = 0.42f, ["markt"] = 0.5f, ["mauer"] = 0.33f, ["wachturm"] = 0.42f,
        };
        static readonly Dictionary<string, float> IconLift = new()
        {
            ["rathaus"] = 0.32f, ["farm"] = 0.3f, ["saegewerk"] = 0.3f, ["steinbruch"] = 0.25f,
            ["mine"] = 0.28f, ["markt"] = 0.25f, ["mauer"] = 0.2f, ["wachturm"] = 0.42f,
        };

        /// Kleines Symbol eines Gebäudes (in ein Quadrat der Größe size).
        public static void BuildingIcon(Painter p, string id, Vector2 center, float size) =>
            Building(p, id, center + V(0, size * IconLift[id]), size / 100f * IconScale[id] * 2.2f);

        // --- Ressourcen ---

        public static void ResourceIcon(Painter p, string res, Vector2 c, float r)
        {
            switch (res)
            {
                case "food":
                    Circle(p, c, r, Pal.Hex("e0a84a"), 3f);
                    p.Arc(c + V(0, r * 0.2f), r * 0.55f, Mathf.PI * 1.1f, Mathf.PI * 1.9f, 10, Pal.Hex("a8742a"), 3f);
                    break;
                case "wood":
                    Box(p, new Rect(c.x - r, c.y - r * 0.5f, r * 2, r), WOODC, 3f);
                    Circle(p, c + V(r, 0), r * 0.5f, Pal.Hex("c49a6c"), 3f);
                    break;
                case "stone":
                    Poly(p, new[] { c + V(-r, r * 0.6f), c + V(-r * 0.6f, -r * 0.7f), c + V(r * 0.5f, -r * 0.8f), c + V(r, r * 0.6f) }, STONE, 3f);
                    break;
                case "ore":
                    Poly(p, new[] { c + V(-r, r * 0.6f), c + V(-r * 0.4f, -r * 0.8f), c + V(r * 0.6f, -r * 0.6f), c + V(r, r * 0.6f) }, Pal.Hex("6b7a8f"), 3f);
                    Circle(p, c + V(-r * 0.2f, 0), r * 0.25f, Pal.Hex("9fd3f0"), 1f);
                    break;
                case "gold":
                    Circle(p, c, r, GOLD, 3f);
                    p.Arc(c, r * 0.6f, 0, Mathf.PI * 2, 20, Pal.Hex("b8862a"), 2f);
                    break;
            }
        }

        // --- Reiter-Symbole ---

        public static void TabIcon(Painter p, string tab, Vector2 c, float s, Color col)
        {
            switch (tab)
            {
                case "Held":
                    Poly(p, new[] { c + V(-22, 20) * s, c + V(-22, -6) * s, c + V(-14, -20) * s, c + V(0, -26) * s, c + V(14, -20) * s, c + V(22, -6) * s, c + V(22, 20) * s }, col, 3f);
                    Box(p, new Rect(c.x - 16 * s, c.y - 4 * s, 32 * s, 6 * s), OUT, 1f);
                    p.Line(c + V(0, 2) * s, c + V(0, 20) * s, OUT, 3f);
                    Poly(p, new[] { c + V(-4, -26) * s, c + V(0, -40) * s, c + V(4, -26) * s }, RED, 2f);
                    break;
                case "Reisen":
                    Poly(p, new[] { c + V(-26, -20) * s, c + V(-8, -26) * s, c + V(8, -20) * s, c + V(26, -26) * s, c + V(26, 20) * s, c + V(8, 26) * s, c + V(-8, 20) * s, c + V(-26, 26) * s }, col, 3f);
                    p.DashedLine(c + V(-18, 14) * s, c + V(10, -6) * s, OUT, 3f, 5f);
                    p.Line(c + V(8, -16) * s, c + V(20, -4) * s, RED, 4f);
                    p.Line(c + V(20, -16) * s, c + V(8, -4) * s, RED, 4f);
                    break;
                case "Base":
                    Box(p, new Rect(c.x - 26 * s, c.y - 8 * s, 52 * s, 30 * s), col, 3f);
                    Box(p, new Rect(c.x - 30 * s, c.y - 26 * s, 16 * s, 48 * s), col, 3f);
                    Box(p, new Rect(c.x + 14 * s, c.y - 26 * s, 16 * s, 48 * s), col, 3f);
                    Crenels(p, c.x - 30 * s, c.x - 14 * s, c.y - 26 * s, 6 * s, col);
                    Crenels(p, c.x + 14 * s, c.x + 30 * s, c.y - 26 * s, 6 * s, col);
                    Box(p, new Rect(c.x - 7 * s, c.y + 6 * s, 14 * s, 16 * s), OUT, 1f);
                    break;
                case "Fortschritt":
                    Poly(p, new[] { c + V(-18, -24) * s, c + V(18, -24) * s, c + V(12, 0) * s, c + V(0, 6) * s, c + V(-12, 0) * s }, col, 3f);
                    p.Arc(c + V(-18, -14) * s, 8 * s, Mathf.PI * 0.5f, Mathf.PI * 1.5f, 8, OUT, 3f);
                    p.Arc(c + V(18, -14) * s, 8 * s, -Mathf.PI * 0.5f, Mathf.PI * 0.5f, 8, OUT, 3f);
                    Box(p, new Rect(c.x - 4 * s, c.y + 6 * s, 8 * s, 10 * s), col, 2f);
                    Box(p, new Rect(c.x - 14 * s, c.y + 16 * s, 28 * s, 8 * s), col, 3f);
                    break;
            }
        }

        /// Nachtblauer Verlauf (oben heller) als Seiten-Hintergrund.
        public static void NavyBg(Painter p, Rect rect)
        {
            const int bands = 32;
            for (var i = 0; i < bands; i++)
            {
                var y0 = rect.y + rect.height * i / bands;
                var col = Color.Lerp(Pal.NavyTop, Pal.Navy, Mathf.SmoothStep(0, 1, i / (float)(bands - 1)));
                p.Rect(new Rect(rect.x, y0, rect.width, rect.height / bands + 1), col);
            }
        }

        /// Holzbrett-Hintergrund mit Maserung.
        public static void Wood(Painter p, Rect rect)
        {
            p.Rect(rect, Pal.Wood);
            const float plank = 96f;
            var y = rect.y;
            var i = 0;
            while (y < rect.yMax)
            {
                var c = i % 2 == 0 ? Pal.Wood : Pal.Wood.Dark(0.06f);
                p.Rect(new Rect(rect.x, y, rect.width, Mathf.Min(plank, rect.yMax - y)), c);
                p.Line(V(rect.x, y), V(rect.xMax, y), Pal.WoodDark, 3f);
                for (var k = 0; k < 3; k++)
                {
                    var gy = y + 22 + k * 24 + (i * 7) % 11;
                    if (gy < rect.yMax)
                        p.Line(V(rect.x + 30 + (i * 53) % 90, gy), V(rect.x + 260 + (i * 97) % 300, gy), Pal.Wood.Dark(0.12f), 2f);
                }
                y += plank;
                i++;
            }
        }
    }
}
