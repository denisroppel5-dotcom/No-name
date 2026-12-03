using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NoName
{
    /// Gemalte Weltkarte (unten Start mit Burg und Turm der Wellen, darüber die 6 Welten).
    public class WorldMap : MonoBehaviour, IPointerClickHandler
    {
        public event Action<string> PlaceTapped;

        public const float StartH = 300f;
        public const float BandH = 360f;

        public static readonly (string id, string name, string desc)[] Worlds =
        {
            ("sonnenwiese", "Sonnenwiese", "Grüne Hügel, Blumen und Windmühlen. Schleime, Wildschweine und Räuber. Stufe 1–10."),
            ("pilzwald", "Pilzwald", "Riesenpilze und leuchtende Sporen. Spinnen und Waldgeister. Stufe 10–20."),
            ("wuestenruinen", "Wüstenruinen", "Sand, Pyramiden und Oasen. Skorpione und Mumien. Stufe 20–30."),
            ("frostgipfel", "Frostgipfel", "Schnee, Eishöhlen und Polarlicht. Eiswölfe und Yetis. Stufe 30–40."),
            ("vulkanschmiede", "Vulkanschmiede", "Lava, Ketten und Ambosse. Feuerkobolde und Magmagolems. Stufe 40–50."),
            ("schattenreich", "Schattenreich", "Schwebende Inseln unter violettem Sternenhimmel. Geisterritter. Stufe 50–60."),
        };

        public static float TotalHeight => StartH + BandH * Worlds.Length;

        Vector2 size;

        public static WorldMap Create(Transform parent)
        {
            var rt = Ui.Node(parent, "WorldMap");
            var map = rt.gameObject.AddComponent<WorldMap>();
            var hit = rt.gameObject.AddShape();
            hit.raycastTarget = true; // unsichtbare Klickfläche
            Ui.Size(map, -1, TotalHeight);
            map.BuildSprites();
            Ui.Fill(ShapeView.Create(rt, map.Paint, "Drawing"));
            // Beschriftungen als echte Texte (Bänder werden darunter gezeichnet)
            map.AddBanner(new Vector2(0.28f, -30), "Deine Burg", 22, true);
            map.AddBanner(new Vector2(0.72f, -40), "Turm der Wellen", 22, true);
            for (var i = 0; i < Worlds.Length; i++)
                map.AddBanner(new Vector2(0.5f, StartH + BandH * (i + 1) - 44), Worlds[i].name, 34, false);
            return map;
        }

        /// x als Anteil der Breite; y: bei fromBottom negativ = Abstand vom unteren Rand, sonst Abstand vom unteren Rand nach oben.
        void AddBanner(Vector2 at, string text, int fs, bool fromBottom)
        {
            var t = Ui.Ink(transform, text, fs);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            var rt = (RectTransform)t.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(at.x, 0);
            rt.sizeDelta = new Vector2(400, fs * 1.4f);
            rt.anchoredPosition = new Vector2(0, fromBottom ? -at.y : at.y);
        }

        static readonly (string tile, Color tint)[] Grounds =
        {
            ("tile_57", Color.white), ("tile_58", new Color(0.55f, 0.75f, 0.6f)), ("tile_01", Color.white),
            ("tile_29", Color.white), ("tile_13", new Color(0.75f, 0.45f, 0.38f)), ("tile_15", new Color(0.5f, 0.4f, 0.75f)),
        };

        /// Boden-Kacheln und gezeichnete Grafiken (Kenney) unter der Zeichnung.
        void BuildSprites()
        {
            var g = Ui.Node(transform, "Ground");
            Ui.Fill(g);
            Strip(g, 0, StartH, "tile_57", Color.white);
            for (var i = 0; i < Worlds.Length; i++) Strip(g, StartH + BandH * i, BandH, Grounds[i].tile, Grounds[i].tint);
            // Start: Burg und Turm
            Deco(g, 0.28f, 40, "struct_06", 170);
            Deco(g, 0.72f, 60, "struct_05", 170);
            for (var k = 0; k < 6; k++) Deco(g, k < 3 ? 0.04f + k * 0.05f : 0.88f + (k - 3) * 0.05f, 20 + (k % 2) * 90, "env_0" + (1 + k % 3), 80);
            // Sonnenwiese
            var b0 = StartH;
            Deco(g, 0.82f, b0 + BandH * 0.18f, "struct_14", 170);
            Deco(g, 0.6f, b0 + BandH * 0.12f, "struct_17", 120);
            string[] trees = { "env_01", "env_02", "env_03" };
            for (var k = 0; k < 5; k++) Deco(g, 0.08f + k * 0.11f, b0 + BandH * (0.35f + (k % 2) * 0.1f), trees[k % 3], 90);
            // Pilzwald: dichter Wald
            var b1 = StartH + BandH;
            for (var k = 0; k < 9; k++) Deco(g, 0.05f + k * 0.11f, b1 + 30 + (k % 3) * 55, trees[(k + 1) % 3], 80).color = new Color(0.6f, 0.8f, 0.65f);
            // Wüste: Felsen
            var b2 = StartH + BandH * 2;
            Deco(g, 0.62f, b2 + 50, "env_15", 110);
            Deco(g, 0.9f, b2 + 150, "env_14", 80);
            // Frost: graue Felsen
            var b3 = StartH + BandH * 3;
            Deco(g, 0.15f, b3 + 40, "env_08", 110);
            Deco(g, 0.85f, b3 + 60, "env_07", 90);
            // Vulkan: Feuer
            var b4 = StartH + BandH * 4;
            for (var k = 0; k < 4; k++) Deco(g, 0.15f + k * 0.23f, b4 + 30 + (k % 2) * 60, "env_20", 70);
        }

        static void Strip(Transform parent, float bottom, float height, string tile, Color tint)
        {
            var holder = Ui.Node(parent, "Band");
            holder.anchorMin = new Vector2(0, 0);
            holder.anchorMax = new Vector2(1, 0);
            holder.offsetMin = new Vector2(0, bottom);
            holder.offsetMax = new Vector2(0, bottom + height);
            Sprites.Tiled(holder, tile, 0.8f).color = tint;
        }

        /// Bild mit Fuß bei (Anteil der Breite, Abstand vom unteren Rand).
        static Image Deco(Transform parent, float fx, float fromBottom, string sprite, float size)
        {
            var img = Sprites.Image(parent, sprite);
            var rt = (RectTransform)img.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(fx, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = new Vector2(0, fromBottom);
            return img;
        }

        Rect Band(int i) => new(0, size.y - StartH - BandH * (i + 1), size.x, BandH);
        Vector2 TowerPos => new(size.x * 0.72f, size.y - 70);

        public void OnPointerClick(PointerEventData e)
        {
            if (e.dragging) return;
            var rt = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var local)) return;
            PlaceTapped?.Invoke(PlaceAt(new Vector2(local.x - rt.rect.xMin, rt.rect.yMax - local.y)));
        }

        public string PlaceAt(Vector2 pos)
        {
            size = ((RectTransform)transform).rect.size;
            if (Vector2.Distance(pos, TowerPos + new Vector2(0, -70)) < 110) return "turm";
            for (var i = 0; i < Worlds.Length; i++)
                if (Band(i).Contains(pos)) return Worlds[i].id;
            return "heimat";
        }

        static Vector2 V(float x, float y) => new(x, y);

        void Banner(Painter p, Vector2 c, string text, int fs)
        {
            var tw = text.Length * fs * 0.56f;
            var r = new Rect(c.x - tw / 2 - 22, c.y - fs * 0.85f, tw + 44, fs * 1.4f);
            var mid = r.y + r.height / 2;
            Art.Poly(p, new[] { V(r.x - 16, r.y), V(r.xMax + 16, r.y), V(r.xMax, mid), V(r.xMax + 16, r.yMax), V(r.x - 16, r.yMax), V(r.x, mid) }, Pal.Parchment, 3);
        }

        void Paint(Painter p)
        {
            size = p.Size;
            var w = size.x;
            Banner(p, V(w * 0.28f, size.y - 30), "Deine Burg", 22);
            Banner(p, TowerPos + V(0, 30), "Turm der Wellen", 22);
            for (var i = 0; i < Worlds.Length; i++) PaintWorld(p, i, Band(i));
            // Weg durch alle Welten
            var prev = V(w * 0.5f, size.y - 40);
            for (var i = 0; i < Worlds.Length; i++)
            {
                var r = Band(i);
                var a = V(w * (i % 2 == 0 ? 0.35f : 0.65f), r.yMax - 60);
                var b = V(w * (i % 2 == 0 ? 0.65f : 0.35f), r.y + 90);
                p.DashedLine(prev, a, new Color(0.25f, 0.15f, 0.05f, 0.8f), 6, 16);
                p.DashedLine(a, b, new Color(0.25f, 0.15f, 0.05f, 0.8f), 6, 16);
                prev = b;
            }
            for (var i = 0; i < Worlds.Length; i++)
            {
                var r = Band(i);
                Banner(p, V(w / 2, r.y + 44), Worlds[i].name, 34);
                var lp = V(w - 60, r.y + 44);
                Art.Circle(p, lp, 24, Pal.WoodDark, 3);
                p.Arc(lp + V(0, -8), 9, Mathf.PI, Mathf.PI * 2, 10, Art.GOLD, 4);
                p.Rect(new Rect(lp.x - 10, lp.y - 6, 20, 16), Art.GOLD);
                p.Line(V(0, r.yMax), V(w, r.yMax), new Color(0, 0, 0, 0.35f), 4);
            }
        }

        // Boden kommt jetzt aus Kacheln; hier nur ein leichter Schatten oben im Band
        static void Ground(Painter p, Rect r, Color top, Color bottom) =>
            p.Rect(new Rect(r.x, r.y, r.width, 70), new Color(0, 0, 0, 0.12f));

        static void PaintWorld(Painter p, int i, Rect r)
        {
            var g = new System.Random(1000 + i);
            float Rf() => (float)g.NextDouble();
            var o = r.position;
            switch (i)
            {
                case 0: // Sonnenwiese
                    Ground(p, r, Pal.Hex("9fd36a"), Pal.Hex("86c454"));
                    var flowers = new[] { Color.white, Pal.Hex("ffd84a"), Pal.Hex("ff7aa8") };
                    for (var k = 0; k < 40; k++) p.Circle(o + V(Rf() * r.width, 90 + Rf() * (r.height - 100)), 5, flowers[k % 3], 10);
                    Art.Circle(p, o + V(r.width * 0.2f, r.height * 0.85f), 18, Pal.Hex("5ed14a"), 3);
                    break;
                case 1: // Pilzwald
                    Ground(p, r, Pal.Hex("2f5d3a"), Pal.Hex("3a7046"));
                    for (var k = 0; k < 30; k++) p.Circle(o + V(Rf() * r.width, 80 + Rf() * (r.height - 90)), 3, new Color(0.7f, 1, 0.8f, 0.8f), 8);
                    for (var k = 0; k < 5; k++)
                    {
                        var q = o + V(70 + k * 140, r.height * (0.75f + (k % 2) * 0.15f));
                        var s = 0.8f + (k % 3) * 0.3f;
                        Art.Box(p, new Rect(q.x - 10 * s, q.y - 50 * s, 20 * s, 50 * s), Pal.Hex("efe3c8"), 3);
                        Art.Poly(p, new[] { q + V(-50, -45) * s, q + V(-30, -85) * s, q + V(0, -95) * s, q + V(30, -85) * s, q + V(50, -45) * s }, Pal.Hex("d63a2f"));
                        p.Circle(q + V(-18, -70) * s, 7 * s, Color.white, 12);
                        p.Circle(q + V(16, -62) * s, 6 * s, Color.white, 12);
                    }
                    break;
                case 2: // Wüstenruinen
                    Ground(p, r, Pal.Hex("f0cf86"), Pal.Hex("e6bd6a"));
                    var py = o + V(r.width * 0.3f, r.height * 0.85f);
                    Art.Poly(p, new[] { py + V(-120, 0), py + V(0, -170), py + V(120, 0) }, Pal.Hex("d9a84e"));
                    Art.Poly(p, new[] { py + V(0, -170), py + V(120, 0), py + V(40, 0) }, Pal.Hex("bf8f3a"), 2);
                    var cq = o + V(r.width * 0.75f, r.height * 0.8f);
                    Art.Box(p, new Rect(cq.x - 8, cq.y - 70, 16, 70), Pal.Hex("4f9a40"), 3);
                    Art.Box(p, new Rect(cq.x - 30, cq.y - 50, 14, 30), Pal.Hex("4f9a40"), 3);
                    Art.Box(p, new Rect(cq.x + 16, cq.y - 60, 14, 26), Pal.Hex("4f9a40"), 3);
                    for (var k = 0; k < 3; k++) Art.Box(p, new Rect(o.x + 480 + k * 40, o.y + r.height * 0.55f, 22, 60 - k * 15), Pal.Hex("cdb38a"), 3);
                    break;
                case 3: // Frostgipfel
                    Ground(p, r, Pal.Hex("cfe6f5"), Pal.Hex("eef7fc"));
                    for (var k = 0; k < 3; k++)
                    {
                        var q = o + V(120 + k * 240, r.height * 0.9f);
                        var top = -210 + (k % 2) * 40;
                        Art.Poly(p, new[] { q + V(-140, 0), q + V(0, top), q + V(140, 0) }, Pal.Hex("8fb3cc"));
                        Art.Poly(p, new[] { q + V(-48, -140 + (k % 2) * 30), q + V(0, top), q + V(48, -140 + (k % 2) * 30) }, Color.white, 3);
                    }
                    for (var k = 0; k < 30; k++) p.Circle(o + V(Rf() * r.width, 70 + Rf() * (r.height - 80)), 3, Color.white, 8);
                    break;
                case 4: // Vulkanschmiede
                    Ground(p, r, Pal.Hex("5a2a1e"), Pal.Hex("3d1d14"));
                    var v = o + V(r.width * 0.5f, r.height * 0.92f);
                    Art.Poly(p, new[] { v + V(-200, 0), v + V(-50, -190), v + V(50, -190), v + V(200, 0) }, Pal.Hex("4a3a36"));
                    Art.Poly(p, new[] { v + V(-50, -190), v + V(-20, -120), v + V(10, -150), v + V(50, -190) }, Pal.Hex("ff7a1a"), 3);
                    p.Line(v + V(-20, -120), v + V(-60, 0), Pal.Hex("ff9a2a"), 10);
                    for (var k = 0; k < 5; k++) p.Circle(v + V(-30 + k * 15, -210 - k * 12), 10 + k * 2, new Color(0.3f, 0.3f, 0.3f, 0.6f), 16);
                    Art.Box(p, new Rect(o.x + 60, o.y + r.height * 0.75f, 70, 30), Pal.Hex("5c6670"), 3);
                    break;
                case 5: // Schattenreich
                    Ground(p, r, Pal.Hex("2a1745"), Pal.Hex("3b2160"));
                    for (var k = 0; k < 50; k++) p.Circle(o + V(Rf() * r.width, 70 + Rf() * (r.height - 80)), 2 + Rf() * 2, new Color(1, 0.95f, 0.7f, 0.9f), 8);
                    for (var k = 0; k < 3; k++)
                    {
                        var q = o + V(130 + k * 230, r.height * (0.6f + (k % 2) * 0.2f));
                        Art.Poly(p, new[] { q + V(-80, 0), q + V(80, 0), q + V(30, 60), q + V(0, 90), q + V(-35, 55) }, Pal.Hex("5a4a7a"));
                        p.Rect(new Rect(q.x - 80, q.y - 8, 160, 10), Pal.Hex("6fae45"));
                    }
                    Art.Circle(p, o + V(r.width * 0.85f, r.height * 0.35f), 30, Pal.Hex("b48cff"), 3);
                    break;
            }
        }
    }
}
