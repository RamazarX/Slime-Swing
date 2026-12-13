using UnityEngine;
using SlimeSwing.Core;
using SlimeSwing.Player;

namespace SlimeSwing.Environment
{
    [RequireComponent(typeof(Collider2D))]
    public class DeathZone : MonoBehaviour
    {
        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<ChameleonController>();
            if (player != null && player.IsAlive)
            {
                player.Die();

                if (!player.IsAlive && GameManager.Instance != null)
                {
                    GameManager.Instance.OnPlayerDied();
                }
            }
        }
    }
}
