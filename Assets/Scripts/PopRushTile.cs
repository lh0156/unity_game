using UnityEngine;

namespace PopRush
{
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public sealed class PopRushTile : MonoBehaviour
    {
        private PopRushGame gameRef;
        private int gridX;
        private int gridY;
        private SpriteRenderer tileRenderer;

        public void Initialize(PopRushGame game, int x, int y, Color startColor)
        {
            gameRef = game;
            gridX = x;
            gridY = y;
            tileRenderer = GetComponent<SpriteRenderer>();
            tileRenderer.color = startColor;
        }

        public void SetColor(Color color)
        {
            if (tileRenderer == null)
            {
                tileRenderer = GetComponent<SpriteRenderer>();
            }

            tileRenderer.color = color;
            transform.localScale = new Vector3(0.93f, 0.93f, 1f);
        }

        public void Pulse(float scale)
        {
            transform.localScale = new Vector3(scale, scale, 1f);
        }

        private void OnMouseDown()
        {
            if (gameRef == null)
            {
                return;
            }

            gameRef.TryPopAt(gridX, gridY);
        }
    }
}
