using UnityEngine;
using SlimeSwing.Player;

namespace SlimeSwing.Environment
{
    [RequireComponent(typeof(Collider2D))]
    public class SawHazard : MonoBehaviour
    {
        [SerializeField] private float rotateSpeed = 240f;
        [SerializeField] private Vector3 moveOffset = new Vector3(0f, 2f, 0f);
        [SerializeField] private float moveSpeed = 1.5f;

        private Vector3 startPos;

        private void Start()
        {
            startPos = transform.position;
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Update()
        {
            transform.Rotate(0f, 0f, -rotateSpeed * Time.deltaTime);
            if (moveOffset.sqrMagnitude > 0.001f)
            {
                float t = (Mathf.Sin(Time.time * moveSpeed) + 1f) * 0.5f;
                transform.position = Vector3.Lerp(startPos, startPos + moveOffset, t);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<ChameleonController>() ?? other.GetComponentInParent<ChameleonController>();
            if (player != null && player.IsAlive)
            {
                player.Die();
            }
        }
    }
}
