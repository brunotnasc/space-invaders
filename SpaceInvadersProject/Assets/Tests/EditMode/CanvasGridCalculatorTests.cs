using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceInvaders.Tests.EditMode
{
    public class CanvasGridCalculatorTests
    {
        private readonly List<Object> createdObjects = new List<Object>();
        private RenderTexture testRenderTexture;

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

            if (testRenderTexture != null)
            {
                testRenderTexture.Release();
                Object.DestroyImmediate(testRenderTexture);
                testRenderTexture = null;
            }
        }

        [Test]
        public void GridDimensions_MatchArcade28By32Layout()
        {
            CanvasGridCalculator calculator = CreateCalculator(out _);

            Assert.AreEqual(28, calculator.CanvasGridColumns);
            Assert.AreEqual(32, calculator.CanvasGridRows);
        }

        [Test]
        public void GetGridCellCenterCanvasPosition_ReturnsExpectedCellCenters()
        {
            CanvasGridCalculator calculator = CreateCalculator(out _);

            Assert.AreEqual(new Vector2(4f, -4f), calculator.GetGridCellCenterCanvasPosition(0, 0));
            Assert.AreEqual(new Vector2(20f, -12f), calculator.GetGridCellCenterCanvasPosition(1, 2));
            Assert.AreEqual(new Vector2(220f, -252f), calculator.GetGridCellCenterCanvasPosition(31, 27));
        }

        [Test]
        public void CanvasAndWorldConversions_RoundTripAccurately()
        {
            CanvasGridCalculator calculator = CreateCalculator(out _);

            Vector2 originalCanvasPosition = calculator.GetGridCellCenterCanvasPosition(10, 14);
            Vector3 worldPosition = calculator.CanvasToWorldPosition(originalCanvasPosition);
            Vector2 roundTrippedCanvasPosition = calculator.WorldToCanvasPosition(worldPosition);

            Assert.AreEqual(0f, worldPosition.z, 1e-4f);
            Assert.AreEqual(originalCanvasPosition.x, roundTrippedCanvasPosition.x, 1e-2f);
            Assert.AreEqual(originalCanvasPosition.y, roundTrippedCanvasPosition.y, 1e-2f);
        }

        private CanvasGridCalculator CreateCalculator(out Camera testCamera)
        {
            GameObject camGo = new GameObject("TestOrthographicCamera");
            createdObjects.Add(camGo);
            testCamera = camGo.AddComponent<Camera>();
            testCamera.orthographic = true;
            testCamera.orthographicSize = 128f;
            camGo.transform.position = new Vector3(0f, 0f, -10f);

            testRenderTexture = new RenderTexture(Mathf.Max(1, Screen.width), Mathf.Max(1, Screen.height), 0);
            testRenderTexture.Create();
            testCamera.targetTexture = testRenderTexture;

            GameObject calcGo = new GameObject("TestCanvasGridCalculator");
            calcGo.SetActive(false);
            createdObjects.Add(calcGo);

            CanvasScaler scaler = calcGo.AddComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(224f, 256f);

            CanvasGridCalculator calculator = calcGo.AddComponent<CanvasGridCalculator>();
            SerializedObject serialized = new SerializedObject(calculator);
            serialized.FindProperty("mainCamera").objectReferenceValue = testCamera;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            calcGo.SetActive(true);
            EditModeTestUtility.InvokeAwake(calculator);
            return calculator;
        }
    }
}
