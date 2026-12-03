using System;
using System.Collections.Generic;
using System.Linq;

namespace NoName
{
    /// Ein Ausrüstungsteil (Rüstung oder Waffe).
    public class Item
    {
        public int id;
        public string slot = "helm";
        public string set = "";
        public string rarity = "common";
        public int level = 1;
        public int region = 1;
        public Dictionary<string, double> affixes = new();
        public double investedGold, investedOre;

        public Dictionary<string, object> ToDict()
        {
            var a = new Dictionary<string, object>();
            foreach (var kv in affixes) a[kv.Key] = kv.Value;
            return new Dictionary<string, object>
            {
                ["id"] = id, ["slot"] = slot, ["set"] = set, ["rarity"] = rarity, ["level"] = level, ["region"] = region,
                ["affixes"] = a, ["gold"] = investedGold, ["ore"] = investedOre,
            };
        }

        /// Liest ein gespeichertes Teil; null, wenn es kaputt ist.
        public static Item FromDict(object o)
        {
            if (Json.Obj(o) is not { } d) return null;
            var it = new Item
            {
                id = (int)Json.Num(Get(d, "id"), -1),
                slot = Get(d, "slot") as string ?? "",
                set = Get(d, "set") as string ?? "",
                rarity = Get(d, "rarity") as string ?? "",
                level = Math.Max(1, (int)Json.Num(Get(d, "level"), 1)),
                region = Math.Clamp((int)Json.Num(Get(d, "region"), 1), 1, 6),
                investedGold = Math.Max(0, Json.Num(Get(d, "gold"), 0)),
                investedOre = Math.Max(0, Json.Num(Get(d, "ore"), 0)),
            };
            if (it.id < 0 || !Items.SlotOrder.Contains(it.slot) || Items.Rarity(it.rarity) == null) return null;
            if (it.set != "" && !Items.Sets.ContainsKey(it.set)) it.set = "";
            it.level = Math.Min(it.level, Items.MaxLevel(it));
            if (Json.Obj(Get(d, "affixes")) is { } a)
                foreach (var kv in a)
                    if (kv.Value is double v && Items.Affixes.ContainsKey(kv.Key)) it.affixes[kv.Key] = v;
            return it;
        }

        static object Get(Dictionary<string, object> d, string k) => d.TryGetValue(k, out var v) ? v : null;
    }

    /// Endwerte des Helden aus Grundwerten, Ausrüstung und Set-Boni.
    public struct HeroStats
    {
        public double hp, atk, def, critChance, critDamage, speed, attacksPerSec, lifesteal, goldMult;
    }

    /// Regeln für Ausrüstung aus dem GDD (Abschnitt 4 und 8). Werte aus items.json.
    public static class Items
    {
        public const int ForgeCap = 10; // ab Stufe 10 braucht es die Schmiede (kommt später)

        static Dictionary<string, object> Cfg => DataDB.Items;
        public static List<string> SlotOrder => Json.Arr(Cfg["slot_order"]).Cast<string>().ToList();
        public static Dictionary<string, object> Sets => Json.Obj(Cfg["sets"]);
        public static Dictionary<string, object> Affixes => Json.Obj(Cfg["affixes"]);
        static double D(string path) => DataDB.Num(path, DataDB.Items);

        public static Dictionary<string, object> Rarity(string id)
        {
            foreach (var r in Json.Arr(Cfg["rarities"]))
                if (Json.Obj(r) is { } d && d["id"] as string == id) return d;
            return null;
        }

        public static List<string> RarityIds => Json.Arr(Cfg["rarities"]).Select(r => Json.Obj(r)["id"] as string).ToList();
        public static string RarityName(string id) => Rarity(id)["name"] as string;
        public static string RarityColor(string id) => Rarity(id)["color"] as string;
        public static string SlotName(string slot) => Json.Obj(Json.Obj(Cfg["slots"])[slot])["name"] as string;
        public static string SetName(string set) => set == "" ? "" : Json.Obj(Sets[set])["name"] as string;
        public static string AffixName(string a) => Json.Obj(Affixes[a])["name"] as string;
        public static int MaxLevel(Item it) => Math.Min((int)Json.Num(Rarity(it.rarity)["max_level"]), ForgeCap);
        public static int RarityMaxLevel(Item it) => (int)Json.Num(Rarity(it.rarity)["max_level"]);

        public static string Name(Item it)
        {
            if (it.slot == "waffe")
            {
                var names = Json.Arr(Cfg["weapon_names"]);
                return names[Math.Clamp(it.region - 1, 0, names.Count - 1)] as string;
            }
            return it.set == "" ? SlotName(it.slot) : SetName(it.set) + "-" + SlotName(it.slot);
        }

        /// Hauptwerte: Basis × Gebiet × Seltenheit × (1 + 0,08 × (Stufe − 1)). Prozentwerte wachsen nicht mit.
        public static Dictionary<string, double> MainStats(Item it)
        {
            var res = new Dictionary<string, double>();
            var rf = Json.Arr(Cfg["region_factor"]);
            var f = Json.Num(rf[Math.Clamp(it.region - 1, 0, rf.Count - 1)]) * Json.Num(Rarity(it.rarity)["mult"]) *
                    (1 + D("level_growth") * (it.level - 1));
            foreach (var kv in Json.Obj(Json.Obj(Json.Obj(Cfg["slots"])[it.slot])["base"]))
                res[kv.Key] = kv.Key.EndsWith("_pct") ? Json.Num(kv.Value) : Math.Round(Json.Num(kv.Value) * f, 1);
            return res;
        }

        /// Alle Werte des Teils (Hauptwerte + Zusatzwerte).
        public static Dictionary<string, double> AllStats(Item it)
        {
            var res = MainStats(it);
            foreach (var kv in it.affixes) res[kv.Key] = (res.TryGetValue(kv.Key, out var v) ? v : 0) + kv.Value;
            return res;
        }

        public static string StatName(string key) => key switch
        {
            "hp" => "Lebenspunkte",
            "def" => "Verteidigung",
            "atk" => "Angriff",
            _ => Affixes.ContainsKey(key) ? AffixName(key) : key,
        };

        public static string StatText(string key, double v) =>
            key.EndsWith("_pct") ? $"+{v:0.#} % {StatName(key)}" : $"{v:0.#} {StatName(key)}";

        // ---------- Leveln & Zerlegen ----------

        /// Kosten für den Schritt von Stufe L auf L+1: Gold = 20 × Kostenfaktor × Gebiet × L^1,5, Erz = 2 × L × Gebiet.
        public static (double gold, double ore) LevelCost(Item it)
        {
            var gold = D("level_cost.gold_base") * Json.Num(Rarity(it.rarity)["cost"]) * it.region * Math.Pow(it.level, D("level_cost.gold_exp"));
            var ore = D("level_cost.ore_per_level") * it.level * it.region;
            return (Math.Round(gold), ore);
        }

        public static Check CanLevel(SaveData s, Item it)
        {
            if (it.level >= RarityMaxLevel(it)) return new Check { ok = false, reason = "Höchststufe erreicht" };
            if (it.level >= MaxLevel(it)) return new Check { ok = false, reason = "Ab Stufe " + ForgeCap + " braucht es die Schmiede (kommt bald)" };
            var (g, o) = LevelCost(it);
            if (s.gold < g) return new Check { ok = false, reason = "Zu wenig Gold" };
            if (Ore(s) < o) return new Check { ok = false, reason = "Zu wenig Erz" };
            return new Check { ok = true, reason = "" };
        }

        public static bool LevelUp(SaveData s, Item it)
        {
            if (!CanLevel(s, it).ok) return false;
            var (g, o) = LevelCost(it);
            s.gold -= g;
            s.resources["ore"] = Ore(s) - o;
            it.investedGold += g;
            it.investedOre += o;
            it.level++;
            return true;
        }

        /// Was Zerlegen bringt: 50 % des Investierten + Erz je nach Seltenheit.
        public static (double gold, double ore) DismantleValue(Item it) =>
            (Math.Floor(it.investedGold * 0.5), Math.Floor(it.investedOre * 0.5) + Json.Num(Rarity(it.rarity)["dismantle_ore"]));

        public static bool Dismantle(SaveData s, Item it)
        {
            if (!s.items.Remove(it)) return false;
            foreach (var k in s.equipped.Where(kv => kv.Value == it.id).Select(kv => kv.Key).ToList()) s.equipped.Remove(k);
            var (g, o) = DismantleValue(it);
            s.gold += g;
            s.resources["ore"] = Ore(s) + o;
            return true;
        }

        static double Ore(SaveData s) => s.resources.TryGetValue("ore", out var o) ? o : 0;

        // ---------- Ausrüsten ----------

        public static Item Find(SaveData s, int id) => s.items.FirstOrDefault(i => i.id == id);

        public static Item Equipped(SaveData s, string slot) =>
            s.equipped.TryGetValue(slot, out var id) ? Find(s, id) : null;

        public static bool IsEquipped(SaveData s, Item it) => Equipped(s, it.slot) == it;

        public static void Equip(SaveData s, Item it)
        {
            if (s.items.Contains(it)) s.equipped[it.slot] = it.id;
        }

        public static void Unequip(SaveData s, string slot) => s.equipped.Remove(slot);

        /// Fügt ein Teil hinzu. Ist das Inventar voll, wird es sofort zerlegt (Erz). Gibt false zurück, wenn zerlegt.
        public static bool Add(SaveData s, Item it)
        {
            it.id = s.nextItemId++;
            if (s.items.Count >= (int)D("drops.inventory_max"))
            {
                s.resources["ore"] = Ore(s) + DismantleValue(it).ore;
                return false;
            }
            s.items.Add(it);
            return true;
        }

        // ---------- Werte des Helden ----------

        public static Dictionary<string, int> SetCounts(SaveData s)
        {
            var res = new Dictionary<string, int>();
            foreach (var slot in SlotOrder)
                if (Equipped(s, slot) is { set: not "" } it) res[it.set] = (res.TryGetValue(it.set, out var c) ? c : 0) + 1;
            return res;
        }

        public static HeroStats Stats(SaveData s)
        {
            var sum = new Dictionary<string, double>();
            void Add(string k, double v) => sum[k] = (sum.TryGetValue(k, out var o) ? o : 0) + v;
            foreach (var slot in SlotOrder)
                if (Equipped(s, slot) is { } it)
                    foreach (var kv in AllStats(it)) Add(kv.Key, kv.Value);
            foreach (var kv in SetCounts(s))
                if (kv.Value >= 2 && Json.Obj(Json.Obj(Sets[kv.Key])["bonus2"]) is { } b)
                    foreach (var bv in b) Add(bv.Key, Json.Num(bv.Value));
            double P(string k) => sum.TryGetValue(k, out var v) ? v / 100.0 : 0;
            double F(string k) => sum.TryGetValue(k, out var v) ? v : 0;
            var baseAtk = Equipped(s, "waffe") != null ? F("atk") : DataDB.Num("weapons.sword.attack");
            return new HeroStats
            {
                hp = Math.Round((DataDB.Num("hero.base_hp") + F("hp")) * (1 + P("hp_pct"))),
                atk = Math.Round(baseAtk * (1 + P("atk_pct")), 1),
                def = Math.Round((DataDB.Num("hero.base_def") + F("def")) * (1 + P("def_pct")), 1),
                critChance = DataDB.Num("hero.crit_chance") + P("crit_pct"),
                critDamage = DataDB.Num("hero.crit_damage") + P("critdmg_pct"),
                speed = DataDB.Num("hero.move_speed_px") * (1 + P("speed_pct")),
                attacksPerSec = DataDB.Num("weapons.sword.attacks_per_sec") * (1 + P("aspd_pct")),
                lifesteal = P("lifesteal_pct"),
                goldMult = 1 + P("gold_pct"),
            };
        }

        // ---------- Beute ----------

        public static string RollRarity(double[] weights, Random rng)
        {
            var ids = RarityIds;
            var total = weights.Sum();
            var r = rng.NextDouble() * total;
            for (var i = 0; i < weights.Length && i < ids.Count; i++)
            {
                if (r < weights[i]) return ids[i];
                r -= weights[i];
            }
            return ids[0];
        }

        /// Seltenheits-Gewichte einer Boss-Truhe: Legendär = min(15 %, w × 0,15 %), Episch = min(35 %, 5 % + w × 0,4 %).
        public static double[] ChestWeights(int wave)
        {
            var leg = Math.Min(15, wave * 0.15);
            var epic = Math.Min(35, 5 + wave * 0.4);
            var rest = 100 - leg - epic;
            var rare = rest * D("drops.chest_rare_share_of_rest");
            return new[] { rest - rare, rare, epic, leg };
        }

        public static double[] RegionWeights(int region) =>
            Json.Arr(Json.Arr(Json.Obj(Cfg["drops"])["region_rarity"])[Math.Clamp(region - 1, 0, 5)]).Select(x => Json.Num(x)).ToArray();

        public static Item Roll(string rarity, int region, Random rng, bool wavebreaker = false)
        {
            var slots = SlotOrder;
            var it = new Item { rarity = rarity, region = region, slot = slots[rng.Next(slots.Count)] };
            if (it.slot != "waffe")
            {
                var pool = wavebreaker
                    ? new List<string> { "wellenbrecher" }
                    : Sets.Where(kv => (int)Json.Num(Json.Obj(kv.Value)["region"]) == region && !Json.Obj(kv.Value).ContainsKey("endless_from_wave"))
                        .Select(kv => kv.Key).ToList();
                if (pool.Count > 0) it.set = pool[rng.Next(pool.Count)];
            }
            var n = (int)Json.Num(Rarity(rarity)["affixes"]);
            var keys = Affixes.Keys.ToList();
            while (it.affixes.Count < n && keys.Count > 0)
            {
                var k = keys[rng.Next(keys.Count)];
                keys.Remove(k);
                var a = Json.Obj(Affixes[k]);
                it.affixes[k] = Math.Round(Json.Num(a["min"]) + rng.NextDouble() * (Json.Num(a["max"]) - Json.Num(a["min"])), 1);
            }
            return it;
        }

        /// Beute nach einer geschafften Welle: Boss-Welle → Truhe (sicher), sonst 25 % Chance.
        public static Item WaveLoot(int wave, Random rng)
        {
            if (CombatMath.BossKind(wave) > 0)
            {
                var wb = wave >= (int)Json.Num(Json.Obj(Sets["wellenbrecher"])["endless_from_wave"]) && rng.NextDouble() < D("drops.wellenbrecher_chance");
                return Roll(RollRarity(ChestWeights(wave), rng), 1, rng, wb);
            }
            return rng.NextDouble() < D("drops.wave_item_chance") ? Roll(RollRarity(RegionWeights(1), rng), 1, rng) : null;
        }
    }
}
