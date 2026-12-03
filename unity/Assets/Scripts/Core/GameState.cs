using System.Collections.Generic;

namespace NoName
{
    /// Der Spielstand. Wird von SaveSystem als JSON gespeichert.
    public class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public double gold;
        public int endlessRecord;
        public string endlessRecordDate = "";
        public Dictionary<string, int> buildings = new();
        public Dictionary<string, double> resources = new();
        public long lastTick;

        public static SaveData NewGame()
        {
            var s = new SaveData();
            Economy.InitState(s);
            return s;
        }

        public Dictionary<string, object> ToDict()
        {
            var b = new Dictionary<string, object>();
            foreach (var kv in buildings) b[kv.Key] = kv.Value;
            var r = new Dictionary<string, object>();
            foreach (var kv in resources) r[kv.Key] = kv.Value;
            return new Dictionary<string, object>
            {
                ["version"] = version,
                ["gold"] = gold,
                ["endless_record"] = endlessRecord,
                ["endless_record_date"] = endlessRecordDate,
                ["buildings"] = b,
                ["resources"] = r,
                ["last_tick"] = lastTick,
            };
        }

        /// Liest einen gespeicherten Stand. Falsche oder fehlende Werte bekommen Startwerte.
        public static SaveData FromDict(Dictionary<string, object> d)
        {
            var s = NewGame();
            if (d == null) return s;
            s.gold = Json.Num(Val(d, "gold"), s.gold);
            s.endlessRecord = (int)Json.Num(Val(d, "endless_record"), s.endlessRecord);
            s.endlessRecordDate = Val(d, "endless_record_date") as string ?? "";
            s.lastTick = (long)Json.Num(Val(d, "last_tick"), 0);
            if (Json.Obj(Val(d, "buildings")) is { } b)
                foreach (var kv in b)
                    if (kv.Value is double) s.buildings[kv.Key] = (int)Json.Num(kv.Value);
            if (Json.Obj(Val(d, "resources")) is { } r)
                foreach (var kv in r)
                    if (kv.Value is double) s.resources[kv.Key] = Json.Num(kv.Value);
            s.version = CurrentVersion;
            return s;
        }

        static object Val(Dictionary<string, object> d, string key) => d.TryGetValue(key, out var v) ? v : null;
    }

    /// Der aktuelle Spielstand (eine Instanz für das ganze Spiel).
    public static class GameState
    {
        public static SaveData Data = SaveData.NewGame();
        public static void Reset() => Data = SaveData.NewGame();
    }
}
