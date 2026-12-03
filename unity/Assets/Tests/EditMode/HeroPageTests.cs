using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace NoName.Tests
{
    public class HeroPageTests
    {
        GameObject root;

        [SetUp] public void Setup()
        {
            GameState.Reset();
            SaveSystem.Key = "test_save";
            root = new GameObject("TestCanvas", typeof(RectTransform), typeof(Canvas));
            ((RectTransform)root.transform).sizeDelta = new Vector2(720, 1100);
        }

        [TearDown] public void Down()
        {
            Object.DestroyImmediate(root);
            PlayerPrefs.DeleteKey("test_save");
            PlayerPrefs.DeleteKey("test_save.bak");
            GameState.Reset();
        }

        static Button Btn(HeroPage p, string id) =>
            p.GetComponentsInChildren<Button>().First(b => b.name == "Btn:" + id);

        [Test] public void EmptyBagShowsHint()
        {
            var p = HeroPage.Create(root.transform).GetComponent<HeroPage>();
            Assert.IsTrue(p.GetComponentsInChildren<Text>().Any(t => t.text.StartsWith("Noch leer")));
        }

        [Test] public void EquipFromSheet()
        {
            var it = new Item { slot = "helm", rarity = "rare", set = "bauernwams" };
            Items.Add(GameState.Data, it);
            var p = HeroPage.Create(root.transform).GetComponent<HeroPage>();
            Assert.IsNotNull(p.transform.Find("Body").GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == "Item:" + it.id));
            p.Open(it);
            Btn(p, "equip").onClick.Invoke();
            Assert.AreEqual(it, Items.Equipped(GameState.Data, "helm"));
            Assert.IsNull(p.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == "Sheet"));
        }

        [Test] public void LevelButtonDisabledWithoutGold()
        {
            var it = new Item { slot = "waffe", rarity = "common" };
            Items.Add(GameState.Data, it);
            GameState.Data.gold = 0;
            var p = HeroPage.Create(root.transform).GetComponent<HeroPage>();
            p.Open(it);
            Assert.IsFalse(Btn(p, "level").interactable);
            GameState.Data.gold = 1000;
            GameState.Data.resources["ore"] = 100;
            p.Open(it);
            Btn(p, "level").onClick.Invoke();
            Assert.AreEqual(2, it.level);
        }

        [Test] public void DismantleNeedsTwoTaps()
        {
            var it = new Item { slot = "hose", rarity = "epic" };
            Items.Add(GameState.Data, it);
            var p = HeroPage.Create(root.transform).GetComponent<HeroPage>();
            p.Open(it);
            Btn(p, "dismantle").onClick.Invoke();
            Assert.AreEqual(1, GameState.Data.items.Count);
            Btn(p, "dismantle").onClick.Invoke();
            Assert.AreEqual(0, GameState.Data.items.Count);
        }

        [Test] public void HeroUsesEquipmentInFight()
        {
            var w = new Item { slot = "waffe", rarity = "legendary" };
            var h = new Item { slot = "helm", rarity = "common" };
            Items.Add(GameState.Data, w);
            Items.Add(GameState.Data, h);
            Items.Equip(GameState.Data, w);
            Items.Equip(GameState.Data, h);
            var hero = Hero.Create(root.transform);
            Assert.AreEqual(22, hero.attack, 1e-9);
            Assert.AreEqual(120, hero.health.max);
            Assert.AreEqual(3, hero.defense, 1e-9);
        }
    }
}
