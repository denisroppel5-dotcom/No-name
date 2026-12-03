using UnityEngine;

namespace NoName
{
    /// Speichert den Spielstand als JSON in PlayerPrefs (im Browser: IndexedDB).
    public static class SaveSystem
    {
        public const string DefaultKey = "save";
        /// Nur für Tests: anderer Schlüssel, damit der echte Spielstand unberührt bleibt.
        public static string Key = DefaultKey;

        public static void Save()
        {
            PlayerPrefs.SetString(Key, Json.Write(GameState.Data.ToDict()));
            PlayerPrefs.Save();
        }

        public static void Load()
        {
            GameState.Reset();
            if (!PlayerPrefs.HasKey(Key)) return;
            var text = PlayerPrefs.GetString(Key);
            var d = Json.Obj(Json.Parse(text));
            if (d == null)
            {
                // Kaputter Stand: Kopie behalten, damit nichts endgültig verloren geht.
                PlayerPrefs.SetString(Key + ".bak", text);
                return;
            }
            if (Json.Num(d.TryGetValue("version", out var v) ? v : null, 1) > SaveData.CurrentVersion)
                PlayerPrefs.SetString(Key + ".newer.bak", text);
            GameState.Data = SaveData.FromDict(d);
        }
    }
}
