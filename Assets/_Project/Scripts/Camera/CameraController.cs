using UnityEngine;

namespace SlimeSwing.Camera
{
    public class CameraController : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private Rigidbody2D targetRb;

        [Header("Follow Settings")]
        [SerializeField] private Vector3 offset = new Vector3(3f, 1f, -13f);
        [SerializeField] private float smoothTime = 0.25f;
        [SerializeField] private float lookAheadFactor = 0.35f;
        [SerializeField] private float minY = -2f;

        private Vector3 currentVelocity;

        [Header("Camera Shake")]
        private float shakeDuration = 0f;
        private float shakeMagnitude = 0.15f;
        private Vector3 shakeOffset = Vector3.zero;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 targetPos = target.position + offset;

            if (targetRb != null)
            {
                float forwardVelocity = Mathf.Max(0f, targetRb.linearVelocity.x);
                targetPos.x += forwardVelocity * lookAheadFactor;
            }

            targetPos.y = Mathf.Max(targetPos.y, minY);

            // Handle Camera Shake
            if (shakeDuration > 0f)
            {
                shakeOffset = Random.insideUnitSphere * shakeMagnitude;
                shakeOffset.z = 0f; // Keep camera Z depth
                shakeDuration -= Time.deltaTime;
            }
            else
            {
                shakeOffset = Vector3.zero;
            }

            transform.position = Vector3.SmoothDamp(transform.position, targetPos + shakeOffset, ref currentVelocity, smoothTime);
        }

        public void SetTarget(Transform newTarget, Rigidbody2D newRb = null)
        {
            target = newTarget;
            targetRb = newRb != null ? newRb : (newTarget != null ? newTarget.GetComponent<Rigidbody2D>() : null);
        }

        public void Shake(float duration = 0.2f, float magnitude = 0.2f)
        {
            shakeDuration = duration;
            shakeMagnitude = magnitude;
        }
    }
}

