using UnityEngine;
using SlimeSwing.Player;

namespace SlimeSwing.Environment
{
    [RequireComponent(typeof(Collider2D))]
    public class LaserHazard : MonoBehaviour
    {
        [SerializeField] private float onDuration = 2.5f;
        [SerializeField] private float offDuration = 1.5f;
        [SerializeField] private GameObject beamVisual;

        private Collider2D col;
        private float timer;
        private bool isOn = true;

        private void Awake()
        {
            col = GetComponent<Collider2D>();
            col.isTrigger = true;
            if (beamVisual == null)
            {
                var rend = GetComponent<MeshRenderer>();
                if (rend != null) beamVisual = gameObject;
            }
        }

        private void Update()
        {
            timer += Time.deltaTime;
            float limit = isOn ? onDuration : offDuration;
            if (timer >= limit)
            {
                timer = 0f;
                isOn = !isOn;
                col.enabled = isOn;
                if (beamVisual != null && beamVisual != gameObject)
                    beamVisual.SetActive(isOn);
                else if (TryGetComponent<MeshRenderer>(out var rend))
                    rend.enabled = isOn;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isOn) return;
            var player = other.GetComponent<ChameleonController>() ?? other.GetComponentInParent<ChameleonController>();
            if (player != null && player.IsAlive)
            {
                player.Die();
            }
        }

        public void SetBeamVisual(GameObject beam) => beamVisual = beam;
    }
}
