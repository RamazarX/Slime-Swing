using UnityEngine;

namespace SlimeSwing.Environment
{
    public class ParallaxBackground : MonoBehaviour
    {
        [SerializeField] private float parallaxFactor = 0.25f;

        private Transform camTransform;
        private Vector3 startPos;
        private Vector3 camStartPos;

        private void Start()
        {
            if (UnityEngine.Camera.main != null)
            {
                camTransform = UnityEngine.Camera.main.transform;
                camStartPos = camTransform.position;
            }
            startPos = transform.position;
        }

        private void LateUpdate()
        {
            if (camTransform == null) return;
            Vector3 delta = camTransform.position - camStartPos;
            transform.position = new Vector3(
                startPos.x + delta.x * parallaxFactor,
                startPos.y + delta.y * (parallaxFactor * 0.5f),
                startPos.z
            );
        }
    }
}
