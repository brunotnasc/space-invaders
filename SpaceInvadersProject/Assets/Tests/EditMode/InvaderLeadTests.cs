using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace SpaceInvaders.Tests.EditMode
{
    public class InvaderLeadTests
    {
        private const float TestOriginX = 50000f;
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
            Physics2D.SyncTransforms();
        }

        [Test]
        public void CheckIfIsLead_WhenFrontInvaderIsBelow_RemainsFalse()
        {
            InvaderController backInvader = CreateTestInvader("BackInvader", new Vector2(TestOriginX, 60f));
            CreateTestInvader("FrontInvader", new Vector2(TestOriginX, 0f));
            Physics2D.SyncTransforms();

            backInvader.CheckIfIsLead();

            Assert.IsFalse(backInvader.IsLead);
        }

        [Test]
        public void CheckIfIsLead_WhenFrontInvaderIsRemoved_BecomesTrue()
        {
            InvaderController backInvader = CreateTestInvader("BackInvader", new Vector2(TestOriginX, 60f));
            InvaderController frontInvader = CreateTestInvader("FrontInvader", new Vector2(TestOriginX, 0f));
            Physics2D.SyncTransforms();

            backInvader.CheckIfIsLead();
            Assert.IsFalse(backInvader.IsLead);

            frontInvader.gameObject.SetActive(false);
            Physics2D.SyncTransforms();

            backInvader.CheckIfIsLead();
            Assert.IsTrue(backInvader.IsLead);
        }

        [Test]
        public void Spawn_ResetsIsLeadToFalse()
        {
            InvaderController invader = CreateTestInvader("SoloInvader", new Vector2(TestOriginX, 60f));
            Physics2D.SyncTransforms();

            invader.CheckIfIsLead();
            Assert.IsTrue(invader.IsLead);

            invader.Spawn(new Vector2(TestOriginX, 60f), Vector2.down);
            invader.StopAllCoroutines();

            Assert.IsFalse(invader.IsLead);
        }

        private InvaderController CreateTestInvader(string name, Vector2 position)
        {
            GameObject go = new GameObject(name);
            go.SetActive(false);
            createdObjects.Add(go);

            int enemyLayer = LayerMask.NameToLayer("Enemy");
            Assert.AreNotEqual(-1, enemyLayer, "Expected an 'Enemy' layer in ProjectSettings/TagManager.asset.");
            go.layer = enemyLayer;
            go.transform.position = position;

            go.AddComponent<SpriteRenderer>();
            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.position = position;

            BoxCollider2D collider = go.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(16f, 16f);

            InvaderController invader = go.AddComponent<InvaderController>();
            go.SetActive(true);
            EditModeTestUtility.InvokeAwake(invader);
            return invader;
        }
    }
}
