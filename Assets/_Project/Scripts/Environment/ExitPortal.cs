using UnityEngine;
using SlimeSwing.Core;
using SlimeSwing.Player;

namespace SlimeSwing.Environment
{
    [RequireComponent(typeof(Collider2D))]
    public class ExitPortal : MonoBehaviour
    {
        [Header("Portal Visuals")]
        [SerializeField] private Transform ringVisual;
        [SerializeField] private float rotationSpeed = 90f;

        private bool isTriggered = false;

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void Update()
        {
            if (ringVisual != null)
            {
                ringVisual.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isTriggered) return;

            var player = other.GetComponent<ChameleonController>();
            if (player != null)
            {
                isTriggered = true;
                player.OnLevelCompleted();

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.OnLevelCompleted();
                }
            }
        }
    }
}
