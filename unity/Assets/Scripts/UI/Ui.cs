using System;
using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Baukasten für die Oberfläche (alles aus Code, keine Szenen-Bastelei nötig).
    public static class Ui
    {
        static Font font;
        /// Runde, moderne Schrift „Fredoka“ SemiBold (SIL Open Font License, siehe Resources/Fonts/OFL_Fredoka.txt).
        public static Font Font => font ??= Resources.Load<Font>("Fonts/Fredoka-SemiBold") ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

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
                // weicher, schmaler Schatten statt dickem Umriss – wirkt moderner und schärfer
                var o = rt.gameObject.AddComponent<Shadow>();
                o.effectColor = new Color(0, 0, 0, 0.55f);
                o.effectDistance = new Vector2(0, -Mathf.Max(size / 16f, 1.5f));
            }
            return t;
        }

        /// Kräftiger Umriss für Text direkt auf dem Spielfeld (z. B. Schadenszahlen).
        public static void Outlined(Text t)
        {
            var sh = t.GetComponent<Shadow>();
            if (sh != null) UnityEngine.Object.DestroyImmediate(sh);
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = Pal.Outline;
            var d = Mathf.Max(t.fontSize / 16f, 1.5f);
            o.effectDistance = new Vector2(d, -d);
        }

        /// Heller Text auf den dunklen Karten.
        public static Text CardText(Transform parent, string text, int size, TextAnchor align = TextAnchor.MiddleCenter) =>
            Label(parent, text, size, Pal.Text, false, align);

        /// Dunkle Tinte auf Pergament.
        public static Text Ink(Transform parent, string text, int size, TextAnchor align = TextAnchor.MiddleCenter) =>
            Label(parent, text, size, Pal.Ink, false, align);

        /// Hintergrund, der seinen Eltern-Bereich füllt. Pergament und Holz kommen als gezeichnete Grafik,
        /// andere Farben (z. B. Seltenheitsrahmen) werden selbst gezeichnet.
        public static readonly Color Card = Pal.Card;
        public static readonly Color CardDark = Pal.Hex("15222d");

        /// Moderne Karte mit runden Ecken und weichem Schatten, füllt den Eltern-Bereich.
        /// Pergament = helle Karte, Holz/Leder = dunkle Karte, andere Farben mit eigenem Rand.
        public static MaskableGraphic Panel(Transform parent, Color fill, Color? border = null, float bw = 6, float rad = 12)
        {
            ShapeView g;
            if (border == null && fill == Pal.Parchment)
                g = ShapeView.Create(parent, p => CardShape(p, Card, Pal.GoldA(0.4f), 26), "Panel");
            else if (border == null && (fill == Pal.WoodDark || fill == Pal.Wood || fill == Pal.Leather))
                g = ShapeView.Create(parent, p =>
                {
                    if (rad <= 0) p.Rect(new Rect(Vector2.zero, p.Size), CardDark);
                    else CardShape(p, CardDark, Pal.GoldA(0.3f), 26);
                }, "Panel");
            else
            {
                var b = border ?? Pal.WoodDark;
                g = ShapeView.Create(parent, p => p.Panel(new Rect(Vector2.zero, p.Size), fill, Mathf.Max(rad, 16), b, Mathf.Min(bw, 4)), "Panel");
            }
            Fill(g);
            g.name = "Panel";
            g.transform.SetAsFirstSibling();
            g.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            return g;
        }

        static void CardShape(Painter p, Color fill, Color border, float rad)
        {
            var r = new Rect(3, 2, p.Size.x - 6, p.Size.y - 8);
            p.Panel(new Rect(r.x, r.y + 6, r.width, r.height), new Color(0, 0, 0, 0.35f), rad, Color.clear, 0);
            p.Panel(r, fill, rad, border, 2);
            // heller Schimmer oben wie bei Glas
            p.Panel(new Rect(r.x + 3, r.y + 3, r.width - 6, Mathf.Min(r.height * 0.45f, 120)), new Color(1, 1, 1, 0.045f), rad - 3, Color.clear, 0);
        }

        /// Moderner Knopf: runde Pille mit leichter Unterkante, Farbe je nach Zweck.
        static void ButtonShape(Painter p, Color c)
        {
            var r = new Rect(2, 2, p.Size.x - 4, p.Size.y - 6);
            var rad = Mathf.Min(r.height / 2, 26);
            p.Panel(new Rect(r.x, r.y + 5, r.width, r.height), c.Dark(0.35f), rad, Color.clear, 0);
            p.Panel(r, c, rad, Color.clear, 0);
            p.Panel(new Rect(r.x + 6, r.y + 4, r.width - 12, r.height * 0.42f), new Color(1, 1, 1, 0.13f), rad - 4, Color.clear, 0);
        }

        static Color ButtonColor(Color color) =>
            color == Pal.Green ? Pal.Hex("3f9a3a")
            : color == Pal.Red ? Pal.Hex("b8402e")
            : color == Pal.Leather || color == Pal.Wood || color == Pal.WoodDark ? Pal.Hex("2f4b63")
            : color;

        public static Button Button(Transform parent, string text, Color color, Vector2 size, int fontSize = 44, Action onClick = null)
        {
            var rt = Node(parent, "Button:" + text);
            rt.sizeDelta = size;
            var col = ButtonColor(color);
            var bg = ShapeView.Create(rt, p => ButtonShape(p, col), "Bg");
            Fill(bg);
            bg.raycastTarget = true;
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
                p.Panel(r, Pal.Hex("0c151d"), r.height / 2, Pal.GoldA(0.35f), 2);
                var f = Mathf.Clamp01(fraction());
                if (f > 0.01f) p.Panel(new Rect(3, 3, (r.width - 6) * f, r.height - 6), col, (r.height - 6) / 2, Color.clear, 0);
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
