using System.Collections.Generic;
using UnityEngine;

namespace NoName
{
    /// Lädt alle Spielwerte aus Resources/Data/*.json. Zugriff per Punkt-Pfad: DataDB.Num("endless.hp_growth").
    public static class DataDB
    {
        static Dictionary<string, object> balance, buildings, items;

        public static Dictionary<string, object> Balance => balance ??= Load("balance");
        public static Dictionary<string, object> Buildings => buildings ??= Load("buildings");
        public static Dictionary<string, object> Items => items ??= Load("items");

        static Dictionary<string, object> Load(string name)
        {
            var asset = Resources.Load<TextAsset>("Data/" + name);
            var d = asset != null ? Json.Obj(Json.Parse(asset.text)) : null;
            if (d == null) Debug.LogError("DataDB: konnte " + name + " nicht lesen");
            return d ?? new Dictionary<string, object>();
        }

        /// Wert unter einem Punkt-Pfad in einer Tabelle (Standard: balance).
        public static object Get(string path, Dictionary<string, object> root = null)
        {
            object node = root ?? Balance;
            foreach (var key in path.Split('.'))
            {
                if (node is Dictionary<string, object> d && d.TryGetValue(key, out var next)) node = next;
                else
                {
                    Debug.LogError("DataDB: unbekannter Pfad '" + path + "'");
                    return null;
                }
            }
            return node;
        }

        public static double Num(string path, Dictionary<string, object> root = null) => Json.Num(Get(path, root));
        public static Dictionary<string, object> Obj(string path, Dictionary<string, object> root = null) => Json.Obj(Get(path, root));
    }
}
