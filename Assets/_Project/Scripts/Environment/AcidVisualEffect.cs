using UnityEngine;

namespace SlimeSwing.Environment
{
    public class AcidVisualEffect : MonoBehaviour
    {
        [SerializeField] private float scrollSpeedX = 0.25f;
        [SerializeField] private float pulseSpeed = 2.5f;

        private Material mat;
        private Vector2 offset;
        private Color baseEmission;

        private void Start()
        {
            var rend = GetComponent<MeshRenderer>();
            if (rend != null)
            {
                mat = rend.material;
                if (mat.HasProperty("_EmissionColor"))
                    baseEmission = mat.GetColor("_EmissionColor");
            }
        }

        private void Update()
        {
            if (mat == null) return;
            offset.x += scrollSpeedX * Time.deltaTime;
            offset.y = Mathf.Sin(Time.time * 1.5f) * 0.05f;
            mat.mainTextureOffset = offset;

            if (mat.HasProperty("_EmissionColor"))
            {
                float pulse = 0.85f + Mathf.Sin(Time.time * pulseSpeed) * 0.2f;
                mat.SetColor("_EmissionColor", baseEmission * pulse);
            }
        }
    }
}
