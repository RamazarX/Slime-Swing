using UnityEngine;
using UnityEngine.InputSystem;
using SlimeSwing.Camera;
using UnityEngine.EventSystems;
using SlimeSwing.UI;
using System.Collections;
using SlimeSwing.Core;


namespace SlimeSwing.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(TongueGrapple))]
    public class ChameleonController : MonoBehaviour
    {
        [Header("Visual Tilt Settings")]
        [SerializeField] private Transform visualRoot;
        [SerializeField] private float tiltSpeed = 12f;
        [SerializeField] private float maxTiltAngle = 40f;

        [Header("Air Control Settings")]
        [SerializeField] private float airControlForce = 5f;
        [SerializeField] private float swingControlForce = 25f;
        [SerializeField] private ParticleSystem acidDeathParticles;



        private Rigidbody2D rb;
        private TongueGrapple grapple;
        private bool isAlive = true;
        private bool hasFinished = false;
        private bool wasPressed = false;
        private bool hasShield = false;
        private Coroutine lowGravityRoutine;

        public bool IsAlive => isAlive;
        public bool HasFinished => hasFinished;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            grapple = GetComponent<TongueGrapple>();

            // Requirement 1: Freeze rotation on Rigidbody2D so physics doesn't spin the player
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.gravityScale = 3f;
        }

        private void Update()
        {
            if (!isAlive || hasFinished || Time.timeScale <= 0f) return;

            HandleInput();
            UpdateVisualTilt();
        }

        private void FixedUpdate()
        {
            if (!isAlive || hasFinished || Time.timeScale <= 0f ) return;

            HandleAirControl();
        }

        private void HandleInput()
        {
            bool isPressed = ReadStickInput();

            if (isPressed && !wasPressed)
            {
                grapple.TryGrapple();
            }
            else if (!isPressed && wasPressed)
            {
                grapple.ReleaseGrapple();
            }

            wasPressed = isPressed;
        }

        private bool ReadStickInput()
        {
            if (HoldButton.GrapplePressed) return true;
            if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed) return true;

            // Игнорируем клик мышкой, если курсор наведен на UI-кнопку (Restart, Left, Right и т.д.)
            bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (!pointerOverUI && Mouse.current != null && Mouse.current.leftButton.isPressed) return true;

            return false;
        }

        private void HandleAirControl()
        {
            float horizontal = 0f;
            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal -= 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal += 1f;
            }

            if (HoldButton.LeftPressed) horizontal -= 1f;
            if (HoldButton.RightPressed) horizontal += 1f;
            horizontal = Mathf.Clamp(horizontal, -1f, 1f);

            if (Mathf.Abs(horizontal) > 0.01f)
            {
                float force = grapple.IsGrappled ? swingControlForce : airControlForce;
                rb.AddForce(new Vector2(horizontal * force, 0f), ForceMode2D.Force);
            }
        }

        private void UpdateVisualTilt()
        {
            if (visualRoot == null) return;

            Vector2 vel = rb.linearVelocity;
            float targetAngle = 0f;

            if (vel.magnitude > 0.2f)
            {
                // Calculate angle from flight velocity vector
                targetAngle = Mathf.Atan2(vel.y, Mathf.Max(vel.x, 0.1f)) * Mathf.Rad2Deg;
                targetAngle = Mathf.Clamp(targetAngle, -maxTiltAngle, maxTiltAngle);
            }

            Quaternion targetRot = Quaternion.Euler(0f, 0f, targetAngle);
            visualRoot.localRotation = Quaternion.Slerp(visualRoot.localRotation, targetRot, tiltSpeed * Time.deltaTime);
        }

        public void Die()
        {
            if (!isAlive) return;
            if (hasShield)
            {
                hasShield = false;
                grapple.ReleaseGrapple();
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15f);
                var camShield = UnityEngine.Camera.main;
                if (camShield != null)
                {
                    var cc = camShield.GetComponent<CameraController>();
                    if (cc != null) cc.Shake(0.2f, 0.18f);
                }
                Debug.Log("[ChameleonController] Shield saved the player!");
                return;
            }

            isAlive = false;
            grapple.ReleaseGrapple();
            // Trigger Camera Shake and Death particles
            var cam = UnityEngine.Camera.main;
            if (cam != null)
            {
                var camController = cam.GetComponent<CameraController>();
                if (camController != null)
                {
                    camController.Shake(0.3f, 0.25f);
                }
            }

            if (acidDeathParticles != null)
            {
                acidDeathParticles.transform.position = transform.position;
                acidDeathParticles.Play();
            }

            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPlayerDied();
            }

        }

        public void OnLevelCompleted()
        {
            hasFinished = true;
            grapple.ReleaseGrapple();
            rb.linearVelocity = Vector2.zero;
        }

                public void ApplySpeedBoost(Vector2 impulse)
        {
            rb.AddForce(impulse, ForceMode2D.Impulse);
            Debug.Log("[ChameleonController] Speed Boost activated!");
        }

        public void ActivateShield()
        {
            hasShield = true;
            Debug.Log("[ChameleonController] Acid Shield activated!");
        }

        public void ActivateLowGravity(float duration)
        {
            if (lowGravityRoutine != null) StopCoroutine(lowGravityRoutine);
            lowGravityRoutine = StartCoroutine(LowGravityRoutine(duration));
        }

        private IEnumerator LowGravityRoutine(float duration)
        {
            rb.gravityScale = 1.4f;
            Debug.Log("[ChameleonController] Low Gravity activated!");
            yield return new WaitForSeconds(duration);
            rb.gravityScale = 3f;
            lowGravityRoutine = null;
        }

        public void SetAcidDeathParticles(ParticleSystem particles) => acidDeathParticles = particles;

        public void SetVisualRoot(Transform visual) => visualRoot = visual;
    }
}