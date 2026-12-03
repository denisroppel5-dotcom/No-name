using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace NoName.Tests
{
    public class ItemTests
    {
        SaveData s;

        [SetUp] public void Setup() => s = SaveData.NewGame();

        static Item Helm(string rarity = "common", int level = 1, string set = "bauernwams") =>
            new() { slot = "helm", rarity = rarity, level = level, set = set, region = 1 };

        [Test] public void MainStatFormula()
        {
            // 20 LP × 1,0 × 1,3 × (1 + 0,08 × 4) = 34,32
            var st = Items.MainStats(Helm("rare", 5));
            Assert.AreEqual(34.3, st["hp"], 0.05);
            Assert.AreEqual(3 * 1.3 * 1.32, st["def"], 0.05);
        }

        [Test] public void PercentMainStatsDoNotScale()
        {
            var it = new Item { slot = "schuhe", rarity = "legendary", level = 10 };
            Assert.AreEqual(3, Items.MainStats(it)["speed_pct"]);
        }

        [Test] public void LevelCostFormula()
        {
            var (g, o) = Items.LevelCost(Helm("epic", 4));
            Assert.AreEqual(Math.Round(20 * 2.5 * 1 * Math.Pow(4, 1.5)), g);
            Assert.AreEqual(8, o);
        }

        [Test] public void LevelUpPaysAndTracks()
        {
            var it = Helm();
            Items.Add(s, it);
            s.gold = 100;
            s.resources["ore"] = 10;
            Assert.IsTrue(Items.LevelUp(s, it));
            Assert.AreEqual(2, it.level);
            Assert.AreEqual(80, s.gold);
            Assert.AreEqual(8, s.resources["ore"]);
            Assert.AreEqual(20, it.investedGold);
        }

        [Test] public void LevelUpBlockedWithoutMoney()
        {
            var it = Helm();
            Items.Add(s, it);
            s.gold = 0;
            Assert.IsFalse(Items.LevelUp(s, it));
            Assert.AreEqual("Zu wenig Gold", Items.CanLevel(s, it).reason);
        }

        [Test] public void ForgeCapsAtTen()
        {
            var it = Helm("legendary", 10);
            s.gold = 1e9;
            s.resources["ore"] = 1e9;
            Assert.IsFalse(Items.CanLevel(s, it).ok);
            StringAssert.Contains("Schmiede", Items.CanLevel(s, it).reason);
        }

        [Test] public void DismantleReturnsHalfPlusOre()
        {
            var it = Helm("epic");
            Items.Add(s, it);
            Items.Equip(s, it);
            it.investedGold = 100;
            it.investedOre = 10;
            s.gold = 0;
            s.resources["ore"] = 0;
            Assert.IsTrue(Items.Dismantle(s, it));
            Assert.AreEqual(50, s.gold);
            Assert.AreEqual(5 + 12, s.resources["ore"]);
            Assert.IsEmpty(s.items);
            Assert.IsNull(Items.Equipped(s, "helm"));
        }

        [Test] public void StatsWithoutItemsAreBase()
        {
            var st = Items.Stats(s);
            Assert.AreEqual(100, st.hp);
            Assert.AreEqual(10, st.atk);
            Assert.AreEqual(0.05, st.critChance, 1e-9);
        }

        [Test] public void EquipAddsStatsAndSetBonus()
        {
            var a = Helm();
            var b = new Item { slot = "brust", rarity = "common", set = "bauernwams" };
            Items.Add(s, a);
            Items.Add(s, b);
            Items.Equip(s, a);
            Assert.AreEqual(120, Items.Stats(s).hp);
            Items.Equip(s, b);
            // (100 + 20 + 35) × 1,10
            Assert.AreEqual(Math.Round(155 * 1.1), Items.Stats(s).hp);
            Assert.AreEqual(9, Items.Stats(s).def, 1e-9);
        }

        [Test] public void WeaponReplacesBaseAttack()
        {
            var w = new Item { slot = "waffe", rarity = "legendary", level = 1 };
            Items.Add(s, w);
            Items.Equip(s, w);
            Assert.AreEqual(22, Items.Stats(s).atk, 1e-9);
        }

        [Test] public void AffixCountMatchesRarity()
        {
            var rng = new Random(3);
            foreach (var r in Items.RarityIds)
            {
                var it = Items.Roll(r, 1, rng);
                Assert.AreEqual((int)Json.Num(Items.Rarity(r)["affixes"]), it.affixes.Count, r);
                Assert.AreEqual(it.slot == "waffe", it.set == "", "Waffen haben kein Set");
                Assert.AreNotEqual("wellenbrecher", it.set);
            }
        }

        [Test] public void ChestWeights()
        {
            var w = Items.ChestWeights(10);
            Assert.AreEqual(1.5, w[3], 1e-9);
            Assert.AreEqual(9, w[2], 1e-9);
            Assert.AreEqual(100, w.Sum(), 1e-9);
            Assert.AreEqual(15, Items.ChestWeights(500)[3], 1e-9);
            Assert.AreEqual(35, Items.ChestWeights(500)[2], 1e-9);
        }

        [Test] public void BossWaveAlwaysDrops()
        {
            var rng = new Random(1);
            for (var i = 0; i < 50; i++) Assert.IsNotNull(Items.WaveLoot(5, rng));
        }

        [Test] public void NormalWaveDropsAboutQuarter()
        {
            var rng = new Random(7);
            var n = Enumerable.Range(0, 4000).Count(_ => Items.WaveLoot(3, rng) != null);
            Assert.AreEqual(1000, n, 120);
        }

        [Test] public void WavebreakerOnlyFromWave20()
        {
            var rng = new Random(2);
            var early = Enumerable.Range(0, 300).Select(_ => Items.WaveLoot(15, rng)).Count(i => i.set == "wellenbrecher");
            var late = Enumerable.Range(0, 300).Select(_ => Items.WaveLoot(20, rng)).Count(i => i.set == "wellenbrecher");
            Assert.AreEqual(0, early);
            Assert.Greater(late, 20);
        }

        [Test] public void FullInventoryDismantlesNewItem()
        {
            for (var i = 0; i < 60; i++) Assert.IsTrue(Items.Add(s, Helm()));
            s.resources["ore"] = 0;
            Assert.IsFalse(Items.Add(s, Helm("rare")));
            Assert.AreEqual(60, s.items.Count);
            Assert.AreEqual(5, s.resources["ore"]);
        }

        [Test] public void SaveRoundTripKeepsItems()
        {
            var it = Helm("epic", 3);
            it.affixes["gold_pct"] = 4.5;
            Items.Add(s, it);
            Items.Equip(s, it);
            var back = SaveData.FromDict(Json.Obj(Json.Parse(Json.Write(s.ToDict()))));
            Assert.AreEqual(1, back.items.Count);
            var b = back.items[0];
            Assert.AreEqual("epic", b.rarity);
            Assert.AreEqual(3, b.level);
            Assert.AreEqual(4.5, b.affixes["gold_pct"]);
            Assert.AreEqual(b, Items.Equipped(back, "helm"));
            Assert.AreEqual(2, back.nextItemId);
        }

        [Test] public void BrokenItemsAreSkipped()
        {
            var d = s.ToDict();
            d["items"] = new List<object>
            {
                "kaputt",
                new Dictionary<string, object> { ["id"] = 4.0, ["slot"] = "nase", ["rarity"] = "common" },
                new Dictionary<string, object> { ["id"] = 5.0, ["slot"] = "helm", ["rarity"] = "rare", ["level"] = 999.0, ["set"] = "gibtsnicht" },
            };
            d["equipped"] = new Dictionary<string, object> { ["waffe"] = 5.0, ["helm"] = "x" };
            var back = SaveData.FromDict(Json.Obj(Json.Parse(Json.Write(d))));
            Assert.AreEqual(1, back.items.Count);
            Assert.AreEqual(10, back.items[0].level);
            Assert.AreEqual("", back.items[0].set);
            Assert.IsEmpty(back.equipped);
            Assert.AreEqual(6, back.nextItemId);
        }

        [Test] public void OldSaveWithoutItemsLoads()
        {
            var old = new Dictionary<string, object> { ["version"] = 1.0, ["gold"] = 50.0 };
            var back = SaveData.FromDict(old);
            Assert.AreEqual(50, back.gold);
            Assert.IsEmpty(back.items);
            Assert.AreEqual(1, back.nextItemId);
        }
    }
}
