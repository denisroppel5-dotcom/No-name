using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace NoName.Tests
{
    public class JsonTests
    {
        [Test] public void RoundTrip()
        {
            var d = new Dictionary<string, object> { ["a"] = 1, ["b"] = "Größe \"x\"", ["c"] = new List<object> { 1.5, true, null } };
            var back = Json.Obj(Json.Parse(Json.Write(d)));
            Assert.AreEqual(1.0, back["a"]);
            Assert.AreEqual("Größe \"x\"", back["b"]);
            Assert.AreEqual(3, Json.Arr(back["c"]).Count);
        }

        [Test] public void BrokenTextGivesNull()
        {
            Assert.IsNull(Json.Parse("{kaputt"));
            Assert.IsNull(Json.Parse(""));
            Assert.IsNull(Json.Parse("{\"a\":1} x"));
        }
    }

    public class DataTests
    {
        [Test] public void LoadsBalance() => Assert.AreEqual(100.0, DataDB.Num("hero.base_hp"));
        [Test] public void SwordRange() => Assert.AreEqual(2.2, DataDB.Num("weapons.sword.range_m"), 1e-9);
        [Test] public void LoadsBuildings() => Assert.AreEqual(8, Economy.Order.Count);
    }

    public class SaveTests
    {
        [SetUp] public void Setup()
        {
            SaveSystem.Key = "test_save";
            foreach (var k in new[] { "test_save", "test_save.bak", "test_save.newer.bak" }) PlayerPrefs.DeleteKey(k);
            GameState.Reset();
        }

        [TearDown] public void Down()
        {
            foreach (var k in new[] { "test_save", "test_save.bak", "test_save.newer.bak" }) PlayerPrefs.DeleteKey(k);
            SaveSystem.Key = SaveSystem.DefaultKey;
            GameState.Reset();
        }

        [Test] public void RoundTrip()
        {
            GameState.Data.gold = 123;
            GameState.Data.buildings["mine"] = 3;
            SaveSystem.Save();
            GameState.Reset();
            SaveSystem.Load();
            Assert.AreEqual(123, GameState.Data.gold);
            Assert.AreEqual(3, GameState.Data.buildings["mine"]);
        }

        [Test] public void MissingGivesDefaults()
        {
            SaveSystem.Load();
            Assert.AreEqual(0, GameState.Data.endlessRecord);
            Assert.AreEqual(1, GameState.Data.buildings["rathaus"]);
        }

        [Test] public void CorruptKeepsBackup()
        {
            PlayerPrefs.SetString("test_save", "{kaputt");
            SaveSystem.Load();
            Assert.AreEqual(0, GameState.Data.endlessRecord);
            Assert.IsTrue(PlayerPrefs.HasKey("test_save.bak"));
        }

        [Test] public void WrongTypesFallBack()
        {
            PlayerPrefs.SetString("test_save", "{\"version\":1,\"gold\":null,\"endless_record\":\"abc\",\"buildings\":{\"farm\":null,\"mine\":3},\"resources\":[1,2]}");
            SaveSystem.Load();
            var d = GameState.Data;
            Assert.AreEqual(0, d.gold);
            Assert.AreEqual(0, d.endlessRecord);
            Assert.AreEqual(1, d.buildings["farm"]);
            Assert.AreEqual(3, d.buildings["mine"]);
            Assert.AreEqual(250, d.resources["wood"]);
        }

        [Test] public void NewerVersionBackedUp()
        {
            PlayerPrefs.SetString("test_save", "{\"version\":99,\"gold\":5}");
            SaveSystem.Load();
            Assert.IsTrue(PlayerPrefs.HasKey("test_save.newer.bak"));
        }

        [Test] public void NewBuildingsGetStartLevel()
        {
            PlayerPrefs.SetString("test_save", "{\"version\":1,\"gold\":5,\"buildings\":{\"rathaus\":2}}");
            SaveSystem.Load();
            Assert.AreEqual(2, GameState.Data.buildings["rathaus"]);
            Assert.AreEqual(1, GameState.Data.buildings["farm"]);
            Assert.AreEqual(0, GameState.Data.buildings["mine"]);
        }
    }

    public class EconomyTests
    {
        SaveData S() => SaveData.NewGame();

        [Test] public void StartBuildings()
        {
            var s = S();
            Assert.AreEqual(1, s.buildings["rathaus"]);
            Assert.AreEqual(1, s.buildings["farm"]);
            Assert.AreEqual(0, s.buildings["mine"]);
            Assert.AreEqual(250, s.resources["wood"]);
        }

        [Test] public void ProductionGrows()
        {
            Assert.AreEqual(60, Economy.ProductionPerHour("farm", 1)["food"], 0.01);
            Assert.AreEqual(78, Economy.ProductionPerHour("farm", 2)["food"], 0.01);
            Assert.AreEqual(0, Economy.ProductionPerHour("farm", 0).Count);
        }

        [Test] public void UpgradeCost()
        {
            Assert.AreEqual(60, Economy.UpgradeCost("farm", 1)["wood"]);
            Assert.AreEqual(102, Economy.UpgradeCost("farm", 2)["wood"]);
            Assert.IsFalse(Economy.UpgradeCost("farm", 4).ContainsKey("ore"));
            Assert.IsTrue(Economy.UpgradeCost("farm", 5).ContainsKey("ore"));
        }

        [Test] public void TickAdds()
        {
            var s = S();
            s.lastTick = 1000;
            var g = Economy.Tick(s, 1000 + 3600);
            Assert.AreEqual(60, g["food"], 0.5);
            Assert.AreEqual(160, s.resources["food"], 0.5);
        }

        [Test] public void TickCappedOffline()
        {
            var s = S();
            s.buildings["rathaus"] = 2;
            Economy.Tick(s, 1);
            Economy.Tick(s, 1 + 100 * 3600);
            Assert.AreEqual(100 + 60 * 8, s.resources["food"], 1);
        }

        [Test] public void StorageCap()
        {
            var s = S();
            s.resources["wood"] = 490;
            s.lastTick = 1000;
            Economy.Tick(s, 1000 + 3600);
            Assert.AreEqual(500, Economy.StorageCap(s));
            Assert.AreEqual(500, (int)s.resources["wood"]);
        }

        [Test] public void UpgradePays()
        {
            var s = S();
            Assert.IsTrue(Economy.Upgrade(s, "steinbruch"));
            Assert.AreEqual(1, s.buildings["steinbruch"]);
            Assert.AreEqual(190, s.resources["wood"]);
            Assert.AreEqual(230, s.resources["stone"]);
        }

        [Test] public void NeedsResources()
        {
            var s = S();
            s.resources["wood"] = 0;
            var r = Economy.CanUpgrade(s, "steinbruch");
            Assert.IsFalse(r.ok);
            StringAssert.Contains("Holz", r.reason);
        }

        [Test] public void LimitedByRathaus()
        {
            var s = S();
            foreach (var k in s.resources.Keys.ToList()) s.resources[k] = 99999;
            StringAssert.Contains("Rathaus", Economy.CanUpgrade(s, "farm").reason);
            Assert.IsFalse(Economy.CanUpgrade(s, "mine").ok);
            Assert.IsTrue(Economy.Upgrade(s, "rathaus"));
            Assert.IsTrue(Economy.CanUpgrade(s, "mine").ok);
        }

        [Test] public void MarketGivesGold()
        {
            var s = S();
            s.buildings["markt"] = 1;
            s.lastTick = 1000;
            Economy.Tick(s, 1000 + 3600);
            Assert.AreEqual(50, s.gold, 0.5);
        }
    }

    public class CombatTests
    {
        [Test] public void Damage()
        {
            Assert.AreEqual(10, CombatMath.Damage(10, 1, false, 1.5, 0), 1e-6);
            Assert.AreEqual(5, CombatMath.Damage(10, 1, false, 1.5, 100), 1e-6);
            Assert.AreEqual(15, CombatMath.Damage(10, 1, true, 1.5, 0), 1e-6);
        }

        [Test] public void EnemyScaling()
        {
            Assert.AreEqual(30, CombatMath.EnemyHp(1, 1), 1e-6);
            Assert.AreEqual(30 * Math.Pow(1.085, 49), CombatMath.EnemyHp(50, 1), 0.01);
            Assert.AreEqual(6, CombatMath.EnemyAtk(1, 1), 1e-6);
            Assert.AreEqual(6, CombatMath.EnemyCount(1));
            Assert.AreEqual(11, CombatMath.EnemyCount(10));
            Assert.AreEqual(30, CombatMath.EnemyCount(200));
        }

        [Test] public void Bosses()
        {
            Assert.AreEqual(0, CombatMath.BossKind(4));
            Assert.AreEqual(1, CombatMath.BossKind(5));
            Assert.AreEqual(2, CombatMath.BossKind(25));
            Assert.AreEqual(10, CombatMath.BossHpMult(1), 1e-6);
            Assert.AreEqual(3, CombatMath.BossAtkMult(2), 1e-6);
        }

        [Test] public void Gold()
        {
            Assert.AreEqual(10, CombatMath.GoldForWave(1));
            Assert.AreEqual(200, CombatMath.GoldForWave(10));
        }

        static List<Spawn> Flat(List<List<Spawn>> p) => p.SelectMany(b => b).ToList();

        [Test] public void WavePlanTotals()
        {
            foreach (var w in new[] { 1, 7, 10, 48 })
                Assert.AreEqual(CombatMath.EnemyCount(w), Flat(WavePlan.Build(w, new System.Random(42))).Count);
            Assert.AreEqual(1, Flat(WavePlan.Build(5, new System.Random(42))).Count(e => e.bossKind == 1));
            Assert.AreEqual(1, Flat(WavePlan.Build(25, new System.Random(42))).Count(e => e.bossKind == 2));
            Assert.IsTrue(Flat(WavePlan.Build(2, new System.Random(42))).All(e => e.type == "slime"));
            Assert.AreEqual(2, WavePlan.Build(9, new System.Random(1)).Count);
            Assert.AreEqual(3, WavePlan.Build(10, new System.Random(1)).Count);
        }

        [Test] public void Records()
        {
            var s = SaveData.NewGame();
            Assert.IsTrue(RunResult.Apply(s, 7, 300, "2026-12-10").newRecord);
            Assert.AreEqual(7, s.endlessRecord);
            Assert.AreEqual(300, s.gold);
            var r = RunResult.Apply(s, 7, 0, "x");
            Assert.IsFalse(r.newRecord);
            Assert.AreEqual(7, r.previousRecord);
        }

        [Test] public void AutoAttackRateAndCombo()
        {
            var a = new AutoAttack(1.6, 3, 1.5);
            var hits = new List<double>();
            for (var i = 0; i < 100; i++) { var m = a.Tick(0.1, true); if (m > 0) hits.Add(m); }
            Assert.AreEqual(16, hits.Count);
            CollectionAssert.AreEqual(new[] { 1.0, 1.0, 1.5, 1.0, 1.0, 1.5 }, hits.Take(6));
            var b = new AutoAttack(1.6, 3, 1.5);
            for (var i = 0; i < 5; i++) Assert.AreEqual(0, b.Tick(1, false));
        }

        [Test] public void FirstSwingIsImmediate()
        {
            var a = new AutoAttack(2.2, 3, 1.5);
            Assert.Greater(a.Tick(0.016, true), 0);
        }

        [Test] public void EnemyStrikeWindsUpAndCanBeDodged()
        {
            var s = new EnemyStrike(0.4, 1.2);
            // In Reichweite: erst Ausholen, kein Sofortschaden
            Assert.IsFalse(s.Tick(0.1, true));
            Assert.IsTrue(s.WindingUp);
            Assert.IsFalse(s.Tick(0.2, true));
            Assert.IsTrue(s.Tick(0.15, true), "nach 0,4 s trifft der Biss");
            Assert.IsFalse(s.WindingUp);
            // Abklingzeit
            Assert.IsFalse(s.Tick(0.5, true));
            // Held weicht während des Ausholens aus -> kein Treffer, Ausholen bricht ab
            var d = new EnemyStrike(0.4, 1.2);
            d.Tick(0.3, true);
            Assert.IsFalse(d.Tick(0.2, false));
            Assert.IsFalse(d.WindingUp);
        }

        [Test] public void HeroInvulnerableAfterHit()
        {
            var g = new HurtGuard(0.5);
            Assert.IsTrue(g.TryHit());
            Assert.IsFalse(g.TryHit());
            g.Tick(0.3);
            Assert.IsFalse(g.TryHit());
            g.Tick(0.25);
            Assert.IsTrue(g.TryHit());
        }
    }
}
