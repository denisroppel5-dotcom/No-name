using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NoName
{
    /// Gezeichnete Burg. Gebäude erscheinen mit ihrer Stufe; nicht gebaute als Bauplatz. Tippen wählt ein Gebäude.
    public class CastleView : MonoBehaviour, IPointerClickHandler
    {
        public event Action<string> BuildingTapped;
        public string selected = "";

        /// Position (Anteil der Fläche) und Grundgröße jedes Gebäudes.
        static readonly Dictionary<string, (Vector2 pos, float scale)> Spots = new()
        {
            ["rathaus"] = (new Vector2(0.5f, 0.52f), 1.0f),
            ["mauer"] = (new Vector2(0.5f, 0.72f), 1.0f),
            ["wachturm"] = (new Vector2(0.17f, 0.66f), 0.9f),
            ["saegewerk"] = (new Vector2(0.15f, 0.36f), 0.8f),
            ["mine"] = (new Vector2(0.84f, 0.36f), 0.85f),
            ["farm"] = (new Vector2(0.2f, 0.95f), 0.85f),
            ["markt"] = (new Vector2(0.52f, 0.95f), 0.85f),
            ["steinbruch"] = (new Vector2(0.84f, 0.95f), 0.85f),
        };

        /// Grafik je Gebäude (Kenney Medieval RTS) und Grundgröße in Pixeln.
        public static readonly Dictionary<string, (string sprite, float px)> Look = new()
        {
            ["rathaus"] = ("struct_06", 230),
            ["mauer"] = ("struct_02", 230),
            ["wachturm"] = ("struct_05", 150),
            ["saegewerk"] = ("struct_21", 150),
            ["mine"] = ("env_17", 150),
            ["farm"] = ("struct_19", 140),
            ["markt"] = ("struct_22", 140),
            ["steinbruch"] = ("env_10", 150),
        };

        ShapeView view, marks;
        RectTransform deco, layer;
        readonly Dictionary<string, Text> badges = new();
        readonly Dictionary<string, Image> badgeBg = new();
        readonly Dictionary<string, List<Image>> pics = new();
        Vector2 size;

        public static CastleView Create(Transform parent)
        {
            var rt = Ui.Node(parent, "Castle");
            var cv = rt.gameObject.AddComponent<CastleView>();
            Sprites.Tiled(rt, "tile_57", 0.8f);
            cv.deco = Ui.Fill(Ui.Node(rt, "Deco"));
            cv.marks = ShapeView.Create(rt, cv.PaintMarks, "Marks");
            Ui.Fill(cv.marks);
            cv.layer = Ui.Fill(Ui.Node(rt, "Buildings"));
            // Klickfläche oben drauf (unsichtbar)
            cv.view = ShapeView.Create(rt, _ => { }, "Hit");
            Ui.Fill(cv.view);
            cv.view.raycastTarget = true;
            foreach (var id in Spots.Keys)
            {
                var bg = Sprites.Image(rt, "buttonRound_beige", "Badge");
                var brt = (RectTransform)bg.transform;
                brt.anchorMin = brt.anchorMax = new Vector2(0, 1);
                brt.sizeDelta = new Vector2(42, 46);
                cv.badgeBg[id] = bg;
                var t = Ui.Ink(bg.transform, "0", 24);
                t.fontStyle = FontStyle.Bold;
                Ui.Fill(t, 0, 0, 0, 4);
                cv.badges[id] = t;
            }
            cv.view.transform.SetAsLastSibling();
            return cv;
        }

        Vector2 Spot(string id) => Vector2.Scale(Spots[id].pos, size);
        float Scale(string id) => Spots[id].scale * (0.85f + 0.03f * Economy.Level(GameState.Data, id));

        public void Refresh()
        {
            size = ((RectTransform)transform).rect.size;
            if (size.x <= 0) return;
            BuildDeco();
            var key = size.x + "|" + string.Join(",", Spots.Keys.Select(i => Economy.Level(GameState.Data, i)));
            if (key != picKey)
            foreach (var id in Spots.Keys.OrderBy(id => Spots[id].pos.y))
            {
                picKey = key;
                if (pics.TryGetValue(id, out var old)) foreach (var i in old) i.gameObject.Kill();
                pics[id] = new List<Image>();
                var lvl = Economy.Level(GameState.Data, id);
                if (lvl <= 0) continue;
                var c = Spot(id);
                var px = Look[id].px * Scale(id) * Mathf.Min(1f, size.x / 720f);
                if (id == "farm") pics[id].Add(Sprites.Place(layer, "tile_56", c + new Vector2(-70 * Scale(id), 6), px * 0.75f));
                if (id == "saegewerk") pics[id].Add(Sprites.Place(layer, "env_05", c + new Vector2(60, 8), px * 0.6f));
                pics[id].Add(Sprites.Place(layer, Look[id].sprite, c + new Vector2(0, 14), px));
                if (id == "wachturm") pics[id].Add(Sprites.Place(layer, Look[id].sprite, new Vector2(size.x - c.x, c.y + 14), px));
            }
            foreach (var kv in badges)
            {
                var c = Spot(kv.Key);
                var b = c + new Vector2(56 * Scale(kv.Key), -16);
                ((RectTransform)badgeBg[kv.Key].transform).anchoredPosition = new Vector2(b.x, -b.y);
                var lvl = Economy.Level(GameState.Data, kv.Key);
                kv.Value.text = lvl.ToString();
                badgeBg[kv.Key].color = lvl > 0 ? Color.white : new Color(0.7f, 0.7f, 0.7f);
            }
            marks.Redraw();
        }

        float decoW = -1;
        string picKey = "";

        /// Bäume, Weg und Felsen (nur neu, wenn sich die Größe ändert).
        void BuildDeco()
        {
            if (Mathf.Approximately(decoW, size.x)) return;
            decoW = size.x;
            for (var i = deco.childCount - 1; i >= 0; i--) deco.GetChild(i).gameObject.Kill();
            var w = size.x;
            var h = size.y;
            // Weg vom Tor nach unten
            for (var y = h * 0.62f; y < h + 100; y += 100) Sprites.Place(deco, "tile_03", new Vector2(w * 0.5f, y + 100), 100);
            var rng = new System.Random(3);
            string[] trees = { "env_01", "env_02", "env_03" };
            for (var i = 0; i < 16; i++)
            {
                var left = i % 2 == 0;
                var x = left ? (float)rng.NextDouble() * w * 0.08f : w - (float)rng.NextDouble() * w * 0.08f;
                var y = 40 + (float)rng.NextDouble() * (h - 40);
                Sprites.Place(deco, trees[rng.Next(3)], new Vector2(x, y), 70 + (float)rng.NextDouble() * 40);
            }
            for (var i = 0; i < 7; i++)
                Sprites.Place(deco, trees[rng.Next(3)], new Vector2(w * (0.08f + i * 0.14f), 50 + (i % 2) * 18), 80);
            Sprites.Place(deco, "env_12", new Vector2(w * 0.35f, h * 0.82f), 50);
            Sprites.Place(deco, "env_19", new Vector2(w * 0.68f, h * 0.6f), 50);
            Sprites.Place(deco, "env_07", new Vector2(w * 0.3f, h * 0.18f), 60);
        }

        bool dirty;

        // Größe geändert: im nächsten Frame neu aufbauen (nicht mitten im Layout-Durchlauf)
        void OnRectTransformDimensionsChange() => dirty = view != null;

        void LateUpdate()
        {
            if (!dirty) return;
            dirty = false;
            Refresh();
        }

        public void OnPointerClick(PointerEventData e)
        {
            var rt = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var local)) return;
            var pos = new Vector2(local.x - rt.rect.xMin, rt.rect.yMax - local.y);
            Tap(pos);
        }

        /// Tippen an einer Stelle (oben-links-Koordinaten).
        public void Tap(Vector2 pos)
        {
            var best = "";
            var bestD = 110f;
            foreach (var id in Spots.Keys)
            {
                var d = Vector2.Distance(pos, Spot(id) + new Vector2(0, -40));
                if (d < bestD)
                {
                    bestD = d;
                    best = id;
                }
            }
            if (best != "") BuildingTapped?.Invoke(best);
        }

        /// Auswahl-Leuchten und Bauplätze (unter den Gebäuden).
        void PaintMarks(Painter p)
        {
            size = p.Size;
            foreach (var id in Spots.Keys)
            {
                var c = Spot(id);
                var s = Scale(id);
                if (id == selected)
                {
                    p.Circle(c + new Vector2(0, -30), 95 * s, new Color(1, 0.9f, 0.4f, 0.35f), 40);
                    p.Arc(c + new Vector2(0, -30), 95 * s, 0, Mathf.PI * 2, 40, new Color(1, 0.85f, 0.3f, 0.9f), 5);
                }
                if (Economy.Level(GameState.Data, id) > 0) continue;
                var white = new Color(1, 1, 1, 0.85f);
                p.Circle(c + new Vector2(0, -30), 42, new Color(0, 0, 0, 0.12f), 24);
                p.Arc(c + new Vector2(0, -30), 42, 0, Mathf.PI * 2, 24, white, 4);
                p.Line(c + new Vector2(-14, -30), c + new Vector2(14, -30), white, 6);
                p.Line(c + new Vector2(0, -44), c + new Vector2(0, -16), white, 6);
            }
        }
    }
}
