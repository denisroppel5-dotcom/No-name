using System;
using System.Collections.Generic;
using System.Linq;

namespace NoName
{
    public struct Check
    {
        public bool ok;
        public string reason;
        public static Check Yes => new() { ok = true, reason = "" };
        public static Check No(string r) => new() { ok = false, reason = r };
    }

    /// Burg-Wirtschaft: Gebäude, Produktion (auch offline), Lager, Ausbau. Werte aus buildings.json.
    public static class Economy
    {
        public static readonly Dictionary<string, string> ResNames = new()
        {
            ["food"] = "Nahrung", ["wood"] = "Holz", ["stone"] = "Stein", ["ore"] = "Erz", ["gold"] = "Gold",
        };

        static Dictionary<string, object> Cfg => DataDB.Buildings;
        static double C(string key) => Json.Num(Cfg[key]);

        public static List<string> Order => Json.Arr(Cfg["order"]).Select(o => (string)o).ToList();
        public static Dictionary<string, object> Building(string id) => Json.Obj(Json.Obj(Cfg["buildings"])[id]);
        public static string Name(string id) => (string)Building(id)["name"];
        public static string Info(string id) => (string)Building(id)["info"];
        public static int MaxLevel => (int)C("max_level");

        public static void InitState(SaveData s)
        {
            s.buildings.Clear();
            foreach (var id in Order) s.buildings[id] = (int)Json.Num(Building(id)["start_level"]);
            s.resources.Clear();
            foreach (var kv in Json.Obj(Cfg["start_resources"])) s.resources[kv.Key] = Json.Num(kv.Value);
            s.lastTick = 0;
        }

        public static int Level(SaveData s, string id) => s.buildings.TryGetValue(id, out var l) ? l : 0;

        public static Dictionary<string, double> ProductionPerHour(string id, int lvl)
        {
            var o = new Dictionary<string, double>();
            if (lvl <= 0) return o;
            foreach (var kv in Json.Obj(Building(id)["produces"]))
                o[kv.Key] = Json.Num(kv.Value) * Math.Pow(C("production_growth"), lvl - 1);
            return o;
        }

        public static Dictionary<string, double> TotalProduction(SaveData s)
        {
            var o = new Dictionary<string, double>();
            foreach (var id in Order)
                foreach (var kv in ProductionPerHour(id, Level(s, id)))
                    o[kv.Key] = (o.TryGetValue(kv.Key, out var v) ? v : 0) + kv.Value;
            return o;
        }

        public static int StorageCap(SaveData s) =>
            (int)(C("storage_base") * Math.Pow(C("storage_growth_per_rathaus"), Level(s, "rathaus") - 1));

        /// Rechnet die Produktion seit dem letzten Tick ein. Gibt die Zugewinne zurück.
        public static Dictionary<string, double> Tick(SaveData s, long now)
        {
            var gained = new Dictionary<string, double>();
            var last = s.lastTick;
            s.lastTick = now;
            if (last <= 0 || now <= last) return gained;
            var hours = Math.Min((now - last) / 3600.0, C("offline_cap_hours"));
            var cap = (double)StorageCap(s);
            foreach (var kv in TotalProduction(s))
            {
                var add = kv.Value * hours;
                if (kv.Key == "gold")
                {
                    s.gold += add;
                    gained["gold"] = add;
                }
                else
                {
                    var before = s.resources.TryGetValue(kv.Key, out var b) ? b : 0;
                    var after = Math.Min(before + add, Math.Max(cap, before));
                    s.resources[kv.Key] = after;
                    gained[kv.Key] = after - before;
                }
            }
            return gained;
        }

        public static Dictionary<string, int> UpgradeCost(string id, int target)
        {
            var g = Math.Pow(C("cost_growth"), target - 1);
            var o = new Dictionary<string, int>();
            var cost = Json.Obj(Building(id)["cost"]);
            foreach (var kv in cost) o[kv.Key] = (int)Math.Round(Json.Num(kv.Value) * g, MidpointRounding.AwayFromZero);
            if (target >= 5)
                o["ore"] = (int)Math.Round(Json.Num(cost.TryGetValue("wood", out var w) ? w : 0) * 0.2 * g, MidpointRounding.AwayFromZero);
            return o;
        }

        public static Check CanUpgrade(SaveData s, string id)
        {
            var lvl = Level(s, id);
            var rh = Level(s, "rathaus");
            if (lvl >= MaxLevel) return Check.No("Höchste Stufe erreicht");
            var need = (int)Json.Num(Building(id)["unlock_rathaus"]);
            if (id != "rathaus" && rh < need) return Check.No("Benötigt Rathaus Stufe " + need);
            if (id != "rathaus" && lvl + 1 > rh) return Check.No("Erst das Rathaus ausbauen");
            foreach (var kv in UpgradeCost(id, lvl + 1))
                if ((s.resources.TryGetValue(kv.Key, out var have) ? have : 0) < kv.Value)
                    return Check.No("Zu wenig " + ResNames[kv.Key]);
            return Check.Yes;
        }

        public static bool Upgrade(SaveData s, string id)
        {
            if (!CanUpgrade(s, id).ok) return false;
            var lvl = Level(s, id);
            foreach (var kv in UpgradeCost(id, lvl + 1)) s.resources[kv.Key] -= kv.Value;
            s.buildings[id] = lvl + 1;
            return true;
        }

        public static int Defense(SaveData s)
        {
            var d = 0;
            foreach (var id in Order)
                d += Level(s, id) * (int)Json.Num(Building(id).TryGetValue("defense", out var v) ? v : 0);
            return d;
        }

        public static long Now() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }
}
