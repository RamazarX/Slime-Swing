using UnityEngine;

namespace SlimeSwing.Environment
{
    public class HookPoint : MonoBehaviour
    {
        [Header("Anchor Settings")]
        [SerializeField] private Transform customAnchor;
        
        [Header("Visual Feedback")]
        [SerializeField] private Renderer ringRenderer;
        [SerializeField] private GameObject targetIndicator;
        [SerializeField] private Color normalColor = new Color(0.2f, 0.8f, 1f, 1f);
        [SerializeField] private Color targetedColor = new Color(1f, 0.9f, 0.2f, 1f);
        [SerializeField] private Color grappledColor = new Color(0.2f, 1f, 0.4f, 1f);

        private Material ringMaterial;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public Vector2 AnchorPosition => customAnchor != null ? (Vector2)customAnchor.position : (Vector2)transform.position;

        private void Awake()
        {
            if (ringRenderer != null)
            {
                ringMaterial = ringRenderer.material;
            }
            SetTargeted(false);
            SetGrappled(false);
        }

        public void SetTargeted(bool isTargeted)
        {
            if (targetIndicator != null)
            {
                targetIndicator.SetActive(isTargeted);
            }

            UpdateColor(isTargeted ? targetedColor : normalColor);
        }

        public void SetGrappled(bool isGrappled)
        {
            if (isGrappled)
            {
                UpdateColor(grappledColor);
            }
        }

        private void UpdateColor(Color color)
        {
            if (ringMaterial == null) return;
            
            if (ringMaterial.HasProperty(BaseColorId))
            {
                ringMaterial.SetColor(BaseColorId, color);
            }
            if (ringMaterial.HasProperty(EmissionColorId))
            {
                ringMaterial.SetColor(EmissionColorId, color * 1.5f);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(AnchorPosition, 0.4f);
        }
    }
}
