using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NoName
{
    /// Gezeichnete Grafiken (Kenney, CC0) aus Resources/Art.
    public static class Sprites
    {
        static readonly Dictionary<string, Sprite> cache = new();

        public static Sprite Get(string name)
        {
            if (cache.TryGetValue(name, out var s) && s != null) return s;
            s = Resources.Load<Sprite>("Art/" + name);
            if (s == null) Debug.LogError("Sprites: fehlt " + name);
            cache[name] = s;
            return s;
        }

        public static Image Image(Transform parent, string sprite, string name = null)
        {
            var rt = Ui.Node(parent, name ?? sprite);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = Get(sprite);
            img.raycastTarget = false;
            return img;
        }

        /// Gekachelte Fläche (z. B. Gras), füllt den Eltern-Bereich.
        public static Image Tiled(Transform parent, string sprite, float tileScale = 1f)
        {
            var img = Image(parent, sprite);
            img.type = UnityEngine.UI.Image.Type.Tiled;
            img.pixelsPerUnitMultiplier = 1f / tileScale;
            Ui.Fill(img);
            return img;
        }

        /// 9-geteiltes Feld (Panel, Knopf), füllt den Eltern-Bereich.
        public static Image Sliced(Transform parent, string sprite, float borderScale = 1.6f)
        {
            var img = Image(parent, sprite);
            img.type = UnityEngine.UI.Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f / borderScale;
            Ui.Fill(img);
            return img;
        }

        /// Setzt ein Bild mit der Mitte seiner Unterkante auf einen Punkt (oben-links-Koordinaten des Elternteils).
        public static Image Place(Transform parent, string sprite, Vector2 footTopLeft, float size)
        {
            var img = Image(parent, sprite);
            var rt = (RectTransform)img.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0);
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = new Vector2(footTopLeft.x, -footTopLeft.y);
            return img;
        }
    }
}
