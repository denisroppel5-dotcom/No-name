using System;
using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Baukasten für die Oberfläche (alles aus Code, keine Szenen-Bastelei nötig).
    public static class Ui
    {
        static Font font;
        /// Mittelalter-Schrift „MedievalSharp“ (SIL Open Font License, siehe Resources/Fonts/OFL.txt).
        public static Font Font => font ??= Resources.Load<Font>("Fonts/MedievalSharp") ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public static RectTransform Node(Transform parent, string name = "Node")
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        /// Füllt den Eltern-Bereich mit Abständen (links, oben, rechts, unten).
        public static T Fill<T>(T c, float l = 0, float t = 0, float r = 0, float b = 0) where T : Component
        {
            var rt = (RectTransform)c.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
            return c;
        }

        /// Oben angedockt, volle Breite, feste Höhe.
        public static T Top<T>(T c, float height, float y = 0) where T : Component
        {
            var rt = (RectTransform)c.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.offsetMin = new Vector2(0, -y - height);
            rt.offsetMax = new Vector2(0, -y);
            return c;
        }

        /// Unten angedockt, volle Breite, feste Höhe.
        public static T Bottom<T>(T c, float height, float y = 0) where T : Component
        {
            var rt = (RectTransform)c.transform;
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.offsetMin = new Vector2(0, y);
            rt.offsetMax = new Vector2(0, y + height);
            return c;
        }

        public static Text Label(Transform parent, string text, int size, Color? color = null, bool outline = true, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var rt = Node(parent, "Label");
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color ?? Pal.Cream;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.supportRichText = false;
            if (outline)
            {
                var o = rt.gameObject.AddComponent<Outline>();
                o.effectColor = Pal.Outline;
                var d = Mathf.Max(size / 14f, 1.5f);
                o.effectDistance = new Vector2(d, -d);
            }
            return t;
        }

        /// Dunkle Tinte auf Pergament.
        public static Text Ink(Transform parent, string text, int size, TextAnchor align = TextAnchor.MiddleCenter) =>
            Label(parent, text, size, Pal.Ink, false, align);

        /// Hintergrund, der seinen Eltern-Bereich füllt. Pergament und Holz kommen als gezeichnete Grafik,
        /// andere Farben (z. B. Seltenheitsrahmen) werden selbst gezeichnet.
        public static MaskableGraphic Panel(Transform parent, Color fill, Color? border = null, float bw = 6, float rad = 12)
        {
            MaskableGraphic g;
            var sprite = border == null ? (fill == Pal.Parchment ? "panel_beige" : fill == Pal.WoodDark || fill == Pal.Wood || fill == Pal.Leather ? "panel_brown" : null) : null;
            if (sprite != null) g = Sprites.Sliced(parent, sprite);
            else
            {
                var b = border ?? Pal.WoodDark;
                g = ShapeView.Create(parent, p => p.Panel(new Rect(Vector2.zero, p.Size), fill, rad, b, bw), "Panel");
                Fill(g);
            }
            g.name = "Panel";
            g.transform.SetAsFirstSibling();
            g.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            return g;
        }

        public static Button Button(Transform parent, string text, Color color, Vector2 size, int fontSize = 44, Action onClick = null)
        {
            var rt = Node(parent, "Button:" + text);
            rt.sizeDelta = size;
            var brown = color == Pal.Leather || color == Pal.WoodDark || color == Pal.Wood;
            var bg = Sprites.Sliced(rt, brown ? "buttonLong_brown" : "buttonLong_beige", 1.4f);
            bg.raycastTarget = true;
            bg.color = brown ? Color.white
                : color == Pal.Green ? new Color(0.62f, 0.92f, 0.45f)
                : color == Pal.Red ? new Color(1f, 0.58f, 0.48f)
                : color.Light(0.45f);
            var b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = bg;
            var cb = b.colors;
            cb.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            cb.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.8f);
            cb.fadeDuration = 0.05f;
            b.colors = cb;
            var t = Label(rt, text, fontSize);
            t.name = "Text";
            Fill(t, 8, 0, 8, 6);
            if (onClick != null) b.onClick.AddListener(() => onClick());
            Size(b, size.x, size.y);
            return b;
        }

        public static void SetText(Button b, string text) => b.GetComponentInChildren<Text>().text = text;

        public static VerticalLayoutGroup VBox(Transform parent, float spacing = 0, int pad = 0, string name = "VBox")
        {
            var rt = Node(parent, name);
            var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = new RectOffset(pad, pad, pad, pad);
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childAlignment = TextAnchor.UpperCenter;
            return v;
        }

        public static HorizontalLayoutGroup HBox(Transform parent, float spacing = 0, int pad = 0, string name = "HBox")
        {
            var rt = Node(parent, name);
            var h = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.padding = new RectOffset(pad, pad, pad, pad);
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = true;
            h.childAlignment = TextAnchor.MiddleCenter;
            return h;
        }

        /// Größenwunsch für Layouts (-1 = egal). flex > 0 = nimmt freien Platz.
        public static LayoutElement Size(Component c, float w = -1, float h = -1, float flexW = -1, float flexH = -1)
        {
            if (!c.TryGetComponent<LayoutElement>(out var le)) le = c.gameObject.AddComponent<LayoutElement>();
            le.minWidth = w;
            le.preferredWidth = w;
            le.minHeight = h;
            le.preferredHeight = h;
            le.flexibleWidth = flexW;
            le.flexibleHeight = flexH;
            return le;
        }

        /// Scrollbereich; gibt den Inhalt (VBox) zurück.
        public static VerticalLayoutGroup Scroll(Transform parent, out ScrollRect sr, float spacing = 12, int pad = 0)
        {
            var root = Node(parent, "Scroll");
            sr = root.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 30;
            var hit = root.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            var vp = Fill(Node(root, "Viewport"));
            vp.gameObject.AddComponent<RectMask2D>();
            var content = VBox(vp, spacing, pad, "Content");
            var crt = (RectTransform)content.transform;
            crt.anchorMin = new Vector2(0, 1);
            crt.anchorMax = new Vector2(1, 1);
            crt.pivot = new Vector2(0.5f, 1);
            crt.offsetMin = crt.offsetMax = Vector2.zero;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.viewport = vp;
            sr.content = crt;
            return content;
        }

        /// Fortschrittsbalken (Holzrahmen, farbige Füllung).
        public static ShapeView Progress(Transform parent, Func<float> fraction, Color? color = null, float height = 28)
        {
            var col = color ?? Pal.Gold;
            var s = ShapeView.Create(parent, p =>
            {
                var r = new Rect(Vector2.zero, p.Size);
                p.Panel(r, Pal.WoodDark, 8, Pal.Ink, 3);
                var f = Mathf.Clamp01(fraction());
                if (f > 0.01f) p.Panel(new Rect(3, 3, (r.width - 6) * f, r.height - 6), col, 6, Color.clear, 0);
            }, "Progress");
            Size(s, -1, height);
            return s;
        }

        /// Liest eine Zahl aus der Web-Adresse (z. B. ?wave=50). Sonst Standard.
        public static int UrlInt(string name, int fallback)
        {
            var url = Application.absoluteURL;
            var q = url.IndexOf('?');
            if (q < 0) return fallback;
            foreach (var part in url.Substring(q + 1).Split('&'))
            {
                var kv = part.Split('=');
                if (kv.Length == 2 && kv[0] == name && int.TryParse(kv[1], out var v)) return v;
            }
            return fallback;
        }

        public static string Short(double v)
        {
            if (v >= 1e6) return (v / 1e6).ToString("0.0") + "M";
            if (v >= 1e4) return (v / 1e3).ToString("0") + "k";
            return ((long)v).ToString();
        }
    }
}
