using System;
using System.Collections.Generic;

namespace NoName
{
    /// Alle Kampf-Formeln aus dem GDD. Werte kommen aus balance.json.
    public static class CombatMath
    {
        static double E(string key) => DataDB.Num("endless." + key);

        public static double Damage(double attack, double mult, bool crit, double critDmg, double defense) =>
            attack * mult * (crit ? critDmg : 1.0) * 100.0 / (100.0 + defense);

        public static double EnemyHp(int wave, double typeMult) => E("base_hp") * Math.Pow(E("hp_growth"), wave - 1) * typeMult;
        public static double EnemyAtk(int wave, double typeMult) => E("base_atk") * Math.Pow(E("atk_growth"), wave - 1) * typeMult;

        public static int EnemyCount(int wave) =>
            Math.Min((int)E("count_base") + (int)E("count_per_2_waves") * (wave / 2), (int)E("count_max"));

        /// 0 = kein Boss, 1 = Boss, 2 = Großboss
        public static int BossKind(int wave)
        {
            if (wave % (int)E("bigboss_every") == 0) return 2;
            if (wave % (int)E("boss_every") == 0) return 1;
            return 0;
        }

        public static double BossHpMult(int kind) => kind == 1 ? E("boss_hp_mult") : kind == 2 ? E("bigboss_hp_mult") : 1.0;
        public static double BossAtkMult(int kind) => kind == 1 ? E("boss_atk_mult") : kind == 2 ? E("bigboss_atk_mult") : 1.0;

        public static int GoldForWave(int wave) =>
            (int)Math.Round(E("gold_base") * Math.Pow(wave, E("gold_exp")), MidpointRounding.AwayFromZero);
    }

    public struct Spawn
    {
        public string type;
        public int bossKind;
    }

    /// Plant, welche Gegner in einer Welle in welchem Schub erscheinen.
    public static class WavePlan
    {
        static string PickType(int wave, Random rng)
        {
            var boar = wave >= 3 ? Math.Clamp((wave - 2) * 0.05, 0, 0.3) : 0;
            var bandit = wave >= 6 ? Math.Clamp((wave - 5) * 0.05, 0, 0.3) : 0;
            var r = rng.NextDouble();
            if (r < boar) return "boar";
            if (r < boar + bandit) return "bandit";
            return "slime";
        }

        public static List<List<Spawn>> Build(int wave, Random rng)
        {
            var total = CombatMath.EnemyCount(wave);
            var kind = CombatMath.BossKind(wave);
            var count = wave < 10 ? 2 : 3;
            var batches = new List<List<Spawn>>();
            for (var i = 0; i < count; i++) batches.Add(new List<Spawn>());
            var normal = total - (kind > 0 ? 1 : 0);
            for (var i = 0; i < normal; i++) batches[i % count].Add(new Spawn { type = PickType(wave, rng), bossKind = 0 });
            if (kind > 0)
            {
                var types = new[] { "slime", "boar", "bandit" };
                batches[count - 1].Add(new Spawn { type = types[rng.Next(types.Length)], bossKind = kind });
            }
            return batches;
        }
    }

    public struct RunOutcome
    {
        public bool newRecord;
        public int previousRecord;
    }

    /// Wertet einen beendeten Endlos-Lauf aus: Gold gutschreiben, Rekord prüfen.
    public static class RunResult
    {
        public static RunOutcome Apply(SaveData s, int waveReached, int goldEarned, string today)
        {
            var prev = s.endlessRecord;
            s.gold += goldEarned;
            var rec = waveReached > prev;
            if (rec)
            {
                s.endlessRecord = waveReached;
                s.endlessRecordDate = today;
            }
            return new RunOutcome { newRecord = rec, previousRecord = prev };
        }
    }

    /// Takt des automatischen Angriffs inkl. Kombo (jeder n-te Treffer stärker).
    public class AutoAttack
    {
        public double interval;
        readonly int comboEvery;
        readonly double comboMult;
        double timer;
        int count;

        public AutoAttack(double attacksPerSec, int comboEvery, double comboMult)
        {
            interval = 1.0 / attacksPerSec;
            this.comboEvery = comboEvery;
            this.comboMult = comboMult;
        }

        /// Gibt den Faktor des Treffers zurück (0 = kein Angriff in diesem Frame).
        public double Tick(double delta, bool canAttack)
        {
            if (!canAttack)
            {
                timer = Math.Max(timer - delta, 0);
                return 0;
            }
            timer -= delta;
            if (timer > 0) return 0;
            timer += interval;
            count++;
            return count % comboEvery == 0 ? comboMult : 1.0;
        }
    }
}
