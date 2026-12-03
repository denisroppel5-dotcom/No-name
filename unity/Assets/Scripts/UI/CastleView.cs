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

        ShapeView view;
        readonly Dictionary<string, Text> badges = new();
        Vector2 size;

        public static CastleView Create(Transform parent)
        {
            var rt = Ui.Node(parent, "Castle");
            var cv = rt.gameObject.AddComponent<CastleView>();
            cv.view = rt.gameObject.AddShape();
            cv.view.raycastTarget = true;
            cv.view.paint = cv.Paint;
            foreach (var id in Spots.Keys)
            {
                var t = Ui.Label(rt, "0", 22, Art.OUT, false);
                t.fontStyle = FontStyle.Bold;
                var trt = (RectTransform)t.transform;
                trt.anchorMin = trt.anchorMax = new Vector2(0, 1);
                trt.sizeDelta = new Vector2(40, 30);
                cv.badges[id] = t;
            }
            return cv;
        }

        Vector2 Spot(string id) => Vector2.Scale(Spots[id].pos, size);
        float Scale(string id) => Spots[id].scale * (0.85f + 0.03f * Economy.Level(GameState.Data, id));

        public void Refresh()
        {
            size = ((RectTransform)transform).rect.size;
            foreach (var kv in badges)
            {
                var c = Spot(kv.Key);
                var b = c + new Vector2(48 * Scale(kv.Key), -12);
                ((RectTransform)kv.Value.transform).anchoredPosition = new Vector2(b.x, -b.y);
                kv.Value.text = Economy.Level(GameState.Data, kv.Key).ToString();
            }
            view.Redraw();
        }

        void OnRectTransformDimensionsChange()
        {
            if (view != null) Refresh();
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

        void Paint(Painter p)
        {
            size = p.Size;
            var w = size.x;
            var h = size.y;
            p.Rect(new Rect(0, 0, w, h), Pal.Hex("f2c98a"));
            p.Rect(new Rect(0, 0, w, h * 0.25f), Pal.Hex("f6dcaa"));
            p.Circle(new Vector2(w * 0.85f, h * 0.1f), 26, Pal.Hex("ffe9a8"));
            p.Polygon(new[] { new Vector2(0, h * 0.3f), new Vector2(w * 0.3f, h * 0.2f), new Vector2(w * 0.6f, h * 0.27f), new Vector2(w, h * 0.18f), new Vector2(w, h), new Vector2(0, h) }, Pal.Hex("8cc260"));
            p.Polygon(new[] { new Vector2(0, h * 0.45f), new Vector2(w * 0.5f, h * 0.4f), new Vector2(w, h * 0.46f), new Vector2(w, h), new Vector2(0, h) }, Art.GRASS);
            p.Polygon(new[] { new Vector2(w * 0.44f, h), new Vector2(w * 0.47f, h * 0.55f), new Vector2(w * 0.53f, h * 0.55f), new Vector2(w * 0.58f, h) }, Pal.Hex("caa36e"));
            for (var i = 0; i < 6; i++) Art.Tree(p, new Vector2(w * (0.04f + i * 0.19f), h * 0.22f + (i % 2) * 14), 0.7f, Pal.Hex("4f9a40"));
            foreach (var id in Spots.Keys.OrderBy(id => Spots[id].pos.y)) PaintBuilding(p, id);
        }

        void PaintBuilding(Painter p, string id)
        {
            var lvl = Economy.Level(GameState.Data, id);
            var c = Spot(id);
            var s = Scale(id);
            if (id == selected) p.Circle(c + new Vector2(0, -6), 75 * s, new Color(1, 0.85f, 0.3f, 0.45f));
            if (lvl > 0)
            {
                Art.Building(p, id, c, s);
                if (id == "wachturm") Art.Building(p, id, new Vector2(size.x - c.x, c.y), s);
            }
            else
            {
                var white = new Color(1, 1, 1, 0.8f);
                p.Arc(c + new Vector2(0, -30), 42, 0, Mathf.PI * 2, 24, white, 4);
                p.Line(c + new Vector2(-14, -30), c + new Vector2(14, -30), white, 6);
                p.Line(c + new Vector2(0, -44), c + new Vector2(0, -16), white, 6);
            }
            Art.Circle(p, c + new Vector2(48 * s, -12), 17, lvl > 0 ? Art.GOLD : Pal.Hex("9a8f80"), 3);
        }
    }
}
