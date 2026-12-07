using UnityEngine;
using UnityEngine.UI;

namespace SpaceInvaders
{
    /// <summary>
    /// Converts between world and canvas coordinates and calculates virtual grid cell positions.
    /// </summary>
    /// <remarks>
    /// The canvases and CanvasScalers emulate the original Space Invaders arcade resolution (224x256),
    /// divided into a virtual 28x32 grid of 8x8 pixel cells used as the reference layout.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasScaler))]
    public class CanvasGridCalculator : MonoBehaviour
    {
        public const int CanvasGridCellSizeX = 8;
        public const int CanvasGridCellSizeY = 8;

        public int CanvasGridRows => (int)canvasScaler.referenceResolution.y / CanvasGridCellSizeY;
        public int CanvasGridColumns => (int)canvasScaler.referenceResolution.x / CanvasGridCellSizeX;

        private Vector2 ScreenSize => new Vector2(Screen.width, Screen.height);
        private Vector2 ScreenScale => ScreenSize / canvasResolution;

        [SerializeField]
        private Camera mainCamera;
        private CanvasScaler canvasScaler;
        private Vector2 canvasResolution;

        public Vector2 WorldToCanvasPosition(Vector3 worldPosition)
        {
            Vector2 screenPosition = mainCamera.WorldToScreenPoint(worldPosition);
            screenPosition.y -= Screen.height;
            Vector2 canvasPosition = screenPosition / ScreenScale;
            return canvasPosition;
        }

        public Vector3 CanvasToWorldPosition(Vector2 canvasPosition)
        {
            Vector2 screenPosition = canvasPosition * ScreenScale;
            screenPosition.y += Screen.height;
            Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);
            worldPosition.z = 0f;
            return worldPosition;
        }

        public Vector2 GetGridCellCenterCanvasPosition(int row, int column)
        {
            float canvasPositionX = CanvasGridCellSizeX * (column + 0.5f);
            float canvasPositionY = -CanvasGridCellSizeY * (row + 0.5f);
            Vector2 canvasPosition = new Vector2(
                Mathf.RoundToInt(canvasPositionX),
                Mathf.RoundToInt(canvasPositionY));
            return canvasPosition;
        }

        private void Awake()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
            canvasScaler = GetComponent<CanvasScaler>();
            canvasResolution = canvasScaler.referenceResolution;
        }
    }
}