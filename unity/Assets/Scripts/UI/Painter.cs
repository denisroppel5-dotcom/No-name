using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Zeichen-Werkzeug wie in Godot: Koordinaten von oben links, y nach unten.
    /// Schreibt Dreiecke in ein UI-Mesh (scharf in jeder Auflösung, keine Bilddateien nötig).
    public class Painter
    {
        readonly VertexHelper vh;
        readonly Rect rect;
        public Vector2 Size => rect.size;

        public Painter(VertexHelper vh, Rect rect)
        {
            this.vh = vh;
            this.rect = rect;
        }

        int V(Vector2 p, Color c)
        {
            var i = vh.currentVertCount;
            vh.AddVert(new Vector3(rect.xMin + p.x, rect.yMax - p.y), c, Vector4.zero);
            return i;
        }

        public void Tri(Vector2 a, Vector2 b, Vector2 c, Color col)
        {
            var i = V(a, col);
            V(b, col);
            V(c, col);
            vh.AddTriangle(i, i + 1, i + 2);
        }

        public void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color col)
        {
            var i = V(a, col);
            V(b, col);
            V(c, col);
            V(d, col);
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i, i + 2, i + 3);
        }

        public void Rect(Rect r, Color c) =>
            Quad(r.min, new Vector2(r.xMax, r.yMin), r.max, new Vector2(r.xMin, r.yMax), c);

        public void RectOutline(Rect r, Color c, float w) =>
            Polyline(new[] { r.min, new Vector2(r.xMax, r.yMin), r.max, new Vector2(r.xMin, r.yMax), r.min }, c, w);

        public void Line(Vector2 a, Vector2 b, Color c, float w)
        {
            var d = b - a;
            if (d.sqrMagnitude < 1e-6f) return;
            var n = new Vector2(-d.y, d.x).normalized * (w / 2);
            Quad(a + n, b + n, b - n, a - n, c);
        }

        public void Polyline(IList<Vector2> pts, Color c, float w)
        {
            for (var i = 0; i + 1 < pts.Count; i++) Line(pts[i], pts[i + 1], c, w);
            if (w > 2.5f)
                for (var i = 0; i < pts.Count; i++) Circle(pts[i], w / 2, c, 8);
        }

        public void DashedLine(Vector2 a, Vector2 b, Color c, float w, float dash)
        {
            var len = Vector2.Distance(a, b);
            var dir = (b - a) / Mathf.Max(len, 0.001f);
            for (var t = 0f; t < len; t += dash * 2)
                Line(a + dir * t, a + dir * Mathf.Min(t + dash, len), c, w);
        }

        public void Circle(Vector2 c, float r, Color col, int seg = 32)
        {
            var center = V(c, col);
            for (var i = 0; i <= seg; i++)
            {
                var a = Mathf.PI * 2 * i / seg;
                V(c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, col);
            }
            for (var i = 0; i < seg; i++) vh.AddTriangle(center, center + 1 + i, center + 2 + i);
        }

        public void Arc(Vector2 c, float r, float a0, float a1, int seg, Color col, float w)
        {
            var pts = new Vector2[seg + 1];
            for (var i = 0; i <= seg; i++)
            {
                var a = Mathf.Lerp(a0, a1, (float)i / seg);
                pts[i] = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            }
            for (var i = 0; i < seg; i++)
            {
                var d = (pts[i + 1] - pts[i]).normalized;
                var n = new Vector2(-d.y, d.x);
                var ni = (pts[i] - c).normalized * (w / 2);
                var nj = (pts[i + 1] - c).normalized * (w / 2);
                Quad(pts[i] + ni, pts[i + 1] + nj, pts[i + 1] - nj, pts[i] - ni, col);
            }
        }

        /// Gefülltes Vieleck (auch nicht-konvex, per Ohr-Abschneiden).
        public void Polygon(IList<Vector2> pts, Color col)
        {
            var n = pts.Count;
            if (n < 3) return;
            var idx = new List<int>(n);
            var area = 0f;
            for (var i = 0; i < n; i++)
            {
                idx.Add(i);
                var a = pts[i];
                var b = pts[(i + 1) % n];
                area += a.x * b.y - b.x * a.y;
            }
            var sign = area >= 0 ? 1f : -1f;
            var guard = 0;
            while (idx.Count > 3 && guard++ < 1000)
            {
                var clipped = false;
                for (var k = 0; k < idx.Count; k++)
                {
                    var ia = idx[(k + idx.Count - 1) % idx.Count];
                    var ib = idx[k];
                    var ic = idx[(k + 1) % idx.Count];
                    Vector2 a = pts[ia], b = pts[ib], c = pts[ic];
                    if (Cross(a, b, c) * sign <= 0) continue;
                    var inside = false;
                    foreach (var j in idx)
                    {
                        if (j == ia || j == ib || j == ic) continue;
                        if (InTri(pts[j], a, b, c)) { inside = true; break; }
                    }
                    if (inside) continue;
                    Tri(a, b, c, col);
                    idx.RemoveAt(k);
                    clipped = true;
                    break;
                }
                if (!clipped) break;
            }
            if (idx.Count >= 3)
                for (var k = 1; k + 1 < idx.Count; k++) Tri(pts[idx[0]], pts[idx[k]], pts[idx[k + 1]], col);
        }

        /// Punkte eines Rechtecks mit runden Ecken.
        public static Vector2[] RoundRectPoints(Rect r, float rad, int seg = 5)
        {
            rad = Mathf.Min(rad, r.width / 2, r.height / 2);
            var pts = new List<Vector2>();
            void Corner(Vector2 c, float a0)
            {
                for (var i = 0; i <= seg; i++)
                {
                    var a = a0 + Mathf.PI / 2 * i / seg;
                    pts.Add(c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rad);
                }
            }
            Corner(new Vector2(r.xMax - rad, r.yMax - rad), 0);
            Corner(new Vector2(r.xMin + rad, r.yMax - rad), Mathf.PI / 2);
            Corner(new Vector2(r.xMin + rad, r.yMin + rad), Mathf.PI);
            Corner(new Vector2(r.xMax - rad, r.yMin + rad), Mathf.PI * 1.5f);
            return pts.ToArray();
        }

        /// Abgerundetes Feld mit Rand (wie StyleBoxFlat in Godot).
        public void Panel(Rect r, Color fill, float rad, Color border, float bw)
        {
            if (bw > 0)
            {
                Polygon(RoundRectPoints(r, rad), border);
                var inner = new Rect(r.x + bw, r.y + bw, r.width - 2 * bw, r.height - 2 * bw);
                Polygon(RoundRectPoints(inner, Mathf.Max(rad - bw, 0)), fill);
            }
            else Polygon(RoundRectPoints(r, rad), fill);
        }

        static float Cross(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

        static bool InTri(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            var d1 = Cross(a, b, p);
            var d2 = Cross(b, c, p);
            var d3 = Cross(c, a, p);
            var neg = d1 < 0 || d2 < 0 || d3 < 0;
            var pos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(neg && pos);
        }
    }

    public static class ShapeExt
    {
        /// Fügt eine Zeichenfläche hinzu (mit dem nötigen CanvasRenderer).
        public static ShapeView AddShape(this GameObject go)
        {
            if (!go.TryGetComponent<CanvasRenderer>(out _)) go.AddComponent<CanvasRenderer>();
            return go.AddComponent<ShapeView>();
        }

        /// Entfernt ein Objekt (auch im Editor-Test).
        public static void Kill(this GameObject go)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(go);
            else UnityEngine.Object.DestroyImmediate(go);
        }
    }

    /// UI-Element, das sich mit einem Painter selbst zeichnet.
    public class ShapeView : MaskableGraphic
    {
        public Action<Painter> paint;

        public static ShapeView Create(Transform parent, Action<Painter> paint, string name = "Shape")
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var s = go.AddShape();
            s.paint = paint;
            s.raycastTarget = false;
            return s;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            if (paint != null && r.width > 0 && r.height > 0) paint(new Painter(vh, r));
        }

        /// Neu zeichnen (wie queue_redraw in Godot).
        public void Redraw() => SetVerticesDirty();
    }
}
