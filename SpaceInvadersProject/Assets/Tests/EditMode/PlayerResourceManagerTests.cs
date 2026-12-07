using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SpaceInvaders.Tests.EditMode
{
    public class PlayerResourceManagerTests
    {
        private readonly List<Object> createdObjects = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            for (int i = createdObjects.Count - 1; i >= 0; i--)
            {
                if (createdObjects[i] != null)
                {
                    Object.DestroyImmediate(createdObjects[i]);
                }
            }
            createdObjects.Clear();
        }

        [Test]
        public void LivesManager_InitializesWithExpectedLivesAndExtraLifeIcons()
        {
            (LivesManager livesManager, Transform iconPanel) = CreateResourceManager<LivesManager>(max: 3, initial: 3);

            Assert.AreEqual(3, livesManager.Lives);
            Assert.AreEqual(3, iconPanel.childCount);
            Assert.AreEqual(2, CountActiveChildren(iconPanel));
        }

        [Test]
        public void LivesManager_GetExtraLife_DecrementsUntilZeroAndReturnsFalseOnFinalLife()
        {
            (LivesManager livesManager, Transform iconPanel) = CreateResourceManager<LivesManager>(max: 3, initial: 3);

            Assert.IsTrue(livesManager.GetExtraLife());
            Assert.AreEqual(2, livesManager.Lives);
            Assert.AreEqual(1, CountActiveChildren(iconPanel));

            Assert.IsTrue(livesManager.GetExtraLife());
            Assert.AreEqual(1, livesManager.Lives);
            Assert.AreEqual(0, CountActiveChildren(iconPanel));

            Assert.IsFalse(livesManager.GetExtraLife());
            Assert.AreEqual(0, livesManager.Lives);

            Assert.IsFalse(livesManager.GetExtraLife());
            Assert.AreEqual(0, livesManager.Lives);
        }

        [Test]
        public void LivesManager_SetResourceCount_ClampsBetweenZeroAndMax()
        {
            (LivesManager livesManager, Transform iconPanel) = CreateResourceManager<LivesManager>(max: 4, initial: 2);

            livesManager.SetResourceCount(99);
            Assert.AreEqual(4, livesManager.Lives);
            Assert.AreEqual(3, CountActiveChildren(iconPanel));

            livesManager.SetResourceCount(-5);
            Assert.AreEqual(0, livesManager.Lives);
            Assert.AreEqual(0, CountActiveChildren(iconPanel));
        }

        [Test]
        public void MissileManager_ConsumeAndAddResourceUnit_ClampsAndUpdatesIcons()
        {
            (MissileManager missileManager, Transform iconPanel) = CreateResourceManager<MissileManager>(max: 3, initial: 1);

            Assert.AreEqual(1, CountActiveChildren(iconPanel));

            Assert.IsTrue(missileManager.Consume());
            Assert.AreEqual(0, CountActiveChildren(iconPanel));

            Assert.IsFalse(missileManager.Consume());
            Assert.AreEqual(0, CountActiveChildren(iconPanel));

            missileManager.AddResourceUnit();
            missileManager.AddResourceUnit();
            missileManager.AddResourceUnit();
            missileManager.AddResourceUnit();
            Assert.AreEqual(3, CountActiveChildren(iconPanel));
        }

        private (TManager manager, Transform iconPanel) CreateResourceManager<TManager>(int max, int initial)
            where TManager : PlayerResourceManager
        {
            GameObject iconPrefab = new GameObject("TestIconPrefab");
            createdObjects.Add(iconPrefab);

            GameObject panelGo = new GameObject("TestIconPanel");
            createdObjects.Add(panelGo);

            GameObject managerGo = new GameObject(typeof(TManager).Name);
            managerGo.SetActive(false);
            createdObjects.Add(managerGo);

            TManager manager = managerGo.AddComponent<TManager>();

            SerializedObject serialized = new SerializedObject(manager);
            serialized.FindProperty("max").intValue = max;
            serialized.FindProperty("initial").intValue = initial;
            serialized.FindProperty("iconPanel").objectReferenceValue = panelGo.transform;
            serialized.FindProperty("iconPrefab").objectReferenceValue = iconPrefab;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            managerGo.SetActive(true);
            EditModeTestUtility.InvokeAwake(manager);
            return (manager, panelGo.transform);
        }

        private static int CountActiveChildren(Transform parent)
        {
            int count = 0;
            for (int i = 0; i < parent.childCount; i++)
            {
                if (parent.GetChild(i).gameObject.activeSelf)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
