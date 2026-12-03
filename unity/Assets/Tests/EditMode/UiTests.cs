using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace NoName.Tests
{
    public class UiTests
    {
        GameObject root;

        [SetUp] public void Setup()
        {
            GameState.Reset();
            root = new GameObject("TestCanvas", typeof(RectTransform), typeof(Canvas));
            ((RectTransform)root.transform).sizeDelta = new Vector2(720, 1400);
        }

        [TearDown] public void Down()
        {
            Object.DestroyImmediate(root);
            GameState.Reset();
        }

        [Test] public void HomeHasFourTabsAndStartsOnReisen()
        {
            var h = Home.Create(root.transform);
            CollectionAssert.AreEqual(new[] { "Held", "Reisen", "Base", "Fortschritt" }, Home.Tabs);
            Assert.AreEqual("Reisen", h.Current);
            Assert.IsNotNull(h.TowerButton);
        }

        [Test] public void SelectTabShowsOnlyThatPage()
        {
            var h = Home.Create(root.transform);
            h.Select("Base");
            Assert.IsTrue(h.Page("Base").activeSelf);
            Assert.IsFalse(h.Page("Reisen").activeSelf);
        }

        [Test] public void BasePageUpgrades()
        {
            var p = BasePage.Create(root.transform);
            Assert.AreEqual(8, p.BuildingTabs.Count());
            p.SelectBuilding("steinbruch");
            Assert.IsTrue(p.UpgradeButton.interactable);
            p.PressUpgrade();
            Assert.AreEqual(1, GameState.Data.buildings["steinbruch"]);
        }

        [Test] public void CastleTapSelectsNearestBuilding()
        {
            var p = BasePage.Create(root.transform);
            var castle = root.GetComponentInChildren<CastleView>();
            string got = null;
            castle.BuildingTapped += id => got = id;
            ((RectTransform)castle.transform).sizeDelta = new Vector2(720, 400);
            castle.Refresh();
            castle.Tap(new Vector2(360, 400 * 0.52f - 40));
            Assert.AreEqual("rathaus", got);
        }

        [Test] public void WorldMapPlaces()
        {
            var m = WorldMap.Create(root.transform);
            var rt = (RectTransform)m.transform;
            rt.sizeDelta = new Vector2(720, WorldMap.TotalHeight);
            Assert.AreEqual("sonnenwiese", m.PlaceAt(new Vector2(100, WorldMap.TotalHeight - WorldMap.StartH - 100)));
            Assert.AreEqual("turm", m.PlaceAt(new Vector2(720 * 0.72f, WorldMap.TotalHeight - 140)));
        }

        [Test] public void SwordReachesBigBossByItsEdge()
        {
            Enemy.All.Clear();
            var hero = Hero.Create(root.transform);
            hero.arena = new Rect(0, 0, 720, 1280);
            hero.pos = new Vector2(300, 600);
            var sword = SwordAttack.Create(hero);
            var boss = Enemy.Spawn(root.transform, "slime", 25, 2, hero, Vector2.zero);
            boss.pos = hero.pos + new Vector2(sword.rangePx + boss.radius - 5, 0);
            Assert.AreEqual(boss, sword.Nearest());
            Enemy.All.Clear();
        }

        [Test] public void EmptyBatchesDoNotHangWave()
        {
            Enemy.All.Clear();
            var hero = Hero.Create(root.transform);
            hero.arena = new Rect(0, 0, 720, 1280);
            var d = new WaveDirector { parent = root.transform, hero = hero };
            var cleared = false;
            d.WaveCleared += _ => cleared = true;
            d.RunBatches(new System.Collections.Generic.List<System.Collections.Generic.List<Spawn>>
            {
                new(), new() { new Spawn { type = "slime", bossKind = 0 } }, new(),
            });
            Assert.AreEqual(1, Enemy.All.Count);
            Enemy.All[0].health.TakeDamage(1e9);
            Assert.IsTrue(cleared);
            Enemy.All.Clear();
        }
    }
}
