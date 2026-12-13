using UnityEngine;
using SlimeSwing.Environment;
using SlimeSwing.Camera;
using SlimeSwing.Core;

namespace SlimeSwing.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class TongueGrapple : MonoBehaviour
    {
        [Header("Grapple Settings")]
        [SerializeField] private float grappleRadius = 12f;
        [SerializeField] private LayerMask hookLayer;
        [SerializeField] private float swingBoostForce = 5f;       // Снизили с 8, чтобы не улетать вслепую
        [SerializeField] private float upwardHopForce = 3.2f;      // Снизили с 4.5 для плавности
        [SerializeField] private float lowVelocityThreshold = 0.8f;

        [Header("Elastic Tongue (Spring)")]
        [SerializeField] private float springFrequency = 2.2f;     // Меньше = мягче резинка (1.5 - 3.0)
        [SerializeField] private float springDamping = 0.25f;      // Гашение колебаний (0.15 - 0.4)
        [SerializeField] private float initialTugFactor = 0.85f;   // Лёгкое натяжение сразу при зацепе
        [SerializeField] private float reelSpeed = 1.4f;           // Плавное подтягивание к крюку
        [SerializeField] private float minRopeDistance = 1.8f;
        [SerializeField] private float maxSpeed = 13f;             // Потолок скорости полёта
        [SerializeField] private float pullAssistForce = 12f;      // Ускоряет подъём к крюку
        [SerializeField] private float baseTongueWidth = 0.22f;    // Обычная толщина языка

        [Header("References")]
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private SpringJoint2D springJoint;
        [SerializeField] private ParticleSystem grappleSplashParticles;
        [SerializeField] private Transform mouthAnchor;

        private Rigidbody2D rb;
        private HookPoint currentHook;
        private HookPoint targetedHook;
        private LineRenderer targetRing;

        public bool IsGrappled => currentHook != null;
        public HookPoint CurrentHook => currentHook;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (!springJoint) springJoint = GetComponent<SpringJoint2D>();
            if (springJoint)
            {
                springJoint.enableCollision = true;
                springJoint.autoConfigureConnectedAnchor = false;
                springJoint.autoConfigureDistance = false;
                springJoint.frequency = springFrequency;
                springJoint.dampingRatio = springDamping;
                springJoint.enabled = false;
            }

            if (!lineRenderer) lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer)
            {
                lineRenderer.positionCount = 2;
                lineRenderer.enabled = false;
            }

            CreateAimVisuals();
        }

        private void Update()
        {
            UpdateTargeting();
            UpdateVisuals();
        }

        private void FixedUpdate()
        {
            if (IsGrappled && springJoint && springJoint.enabled && currentHook != null)
            {
                if (springJoint.distance > minRopeDistance)
                {
                    springJoint.distance = Mathf.MoveTowards(springJoint.distance, minRopeDistance, reelSpeed * Time.fixedDeltaTime);
                }

                // Дополнительная тяга к крюку, чтобы мягкая резинка не провисала и бодро тянула вверх
                Vector2 toHook = currentHook.AnchorPosition - rb.position;
                if (toHook.magnitude > minRopeDistance)
                {
                    rb.AddForce(toHook.normalized * pullAssistForce, ForceMode2D.Force);
                }
            }

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }

        private void UpdateTargeting()
        {
            if (IsGrappled) return;
            HookPoint bestHook = FindBestHook();
            if (bestHook != targetedHook)
            {
                if (targetedHook) targetedHook.SetTargeted(false);
                targetedHook = bestHook;
                if (targetedHook) targetedHook.SetTargeted(true);
            }
        }

        private HookPoint FindBestHook()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(rb.position, grappleRadius, hookLayer);
            HookPoint bestHook = null;
            float bestScore = float.MaxValue;
            foreach (var col in colliders)
            {
                var hook = col.GetComponent<HookPoint>() ?? col.GetComponentInParent<HookPoint>();
                if (!hook) continue;
                Vector2 toHook = hook.AnchorPosition - rb.position;
                float distance = toHook.magnitude;
                if (distance > grappleRadius) continue;
                float forwardBonus = toHook.x > 0.5f ? -4f : 2f;
                float score = distance + forwardBonus;
                if (score < bestScore) { bestScore = score; bestHook = hook; }
            }
            return bestHook;
        }

        public bool TryGrapple()
        {
            if (IsGrappled) return true;
            HookPoint target = targetedHook ?? FindBestHook();
            if (!target) return false;
            AttachToHook(target);
            return true;
        }

        public void ReleaseGrapple()
        {
            if (!IsGrappled) return;
            if (currentHook)
            {
                currentHook.SetGrappled(false);
                currentHook.SetTargeted(false);
                currentHook = null;
            }
            if (springJoint) springJoint.enabled = false;
            if (lineRenderer) lineRenderer.enabled = false;
        }

        private void AttachToHook(HookPoint hook)
        {
            currentHook = hook;
            currentHook.SetGrappled(true);

            Vector2 playerPos = rb.position;
            Vector2 hookPos = hook.AnchorPosition;
            Vector2 toHook = (hookPos - playerPos).normalized;

            if (springJoint)
            {
                springJoint.autoConfigureConnectedAnchor = false;
                springJoint.autoConfigureDistance = false;
                springJoint.connectedAnchor = hookPos;
                springJoint.distance = Mathf.Max(minRopeDistance, Vector2.Distance(playerPos, hookPos) * initialTugFactor);
                springJoint.frequency = springFrequency;
                springJoint.dampingRatio = springDamping;
                springJoint.enabled = true;
            }

            if (lineRenderer) lineRenderer.enabled = true;

            Vector2 tangent = new Vector2(-toHook.y, toHook.x);
            Vector2 velocity = rb.linearVelocity;

            if (velocity.magnitude < lowVelocityThreshold)
            {
                if (tangent.x < 0) tangent = -tangent;
                rb.AddForce(tangent * swingBoostForce, ForceMode2D.Impulse);
                rb.AddForce(Vector2.up * upwardHopForce, ForceMode2D.Impulse);
            }
            else
            {
                if (Vector2.Dot(velocity, tangent) < 0) tangent = -tangent;
                rb.AddForce(tangent * swingBoostForce, ForceMode2D.Impulse);
            }

            var cam = UnityEngine.Camera.main;
            if (cam != null)
            {
                var camController = cam.GetComponent<CameraController>();
                if (camController != null)
                {
                    camController.Shake(0.15f, 0.12f);
                }
            }

            if (grappleSplashParticles != null)
            {
                grappleSplashParticles.transform.position = hookPos;
                grappleSplashParticles.Play();
            }
            AudioManager.Instance?.PlayGrapple();
        }

        private void UpdateVisuals()
        {
            if (lineRenderer && lineRenderer.enabled && currentHook)
            {
                Vector3 startPos = mouthAnchor ? mouthAnchor.position : transform.position;
                Vector3 endPos = (Vector3)currentHook.AnchorPosition;
                endPos.z = startPos.z;
                lineRenderer.SetPosition(0, startPos);
                lineRenderer.SetPosition(1, endPos);

                // Чем сильнее натянут язык относительно текущей длины пружины, тем он тоньше
                float actualDist = Vector2.Distance(startPos, endPos);
                float stretch = actualDist / Mathf.Max(0.5f, springJoint.distance);
                float dynamicWidth = Mathf.Clamp(baseTongueWidth / Mathf.Max(0.6f, stretch), 0.08f, 0.35f);
                lineRenderer.startWidth = dynamicWidth;
                lineRenderer.endWidth = dynamicWidth * 0.85f;
            }

            bool showAim = !IsGrappled && targetedHook != null;
            if (targetRing != null)
            {
                targetRing.enabled = showAim;
                if (showAim) DrawRing(targetRing, targetedHook.AnchorPosition, 0.75f);
            }
        }

        public void SetMouthAnchor(Transform anchor) => mouthAnchor = anchor;
        public void SetHookLayer(LayerMask mask) => hookLayer = mask;
        public void SetGrappleSplashParticles(ParticleSystem particles) => grappleSplashParticles = particles;

        public void ActivateLongTongue(float extraRadius)
        {
            grappleRadius += extraRadius;
            Debug.Log($"[TongueGrapple] Long Tongue activated! New radius: {grappleRadius}");
        }

        private void CreateAimVisuals()
        {
            var mat = new Material(Shader.Find("Sprites/Default"));
            var ringObj = new GameObject("TargetHookRing");
            ringObj.transform.SetParent(transform, false);
            targetRing = ringObj.AddComponent<LineRenderer>();
            targetRing.loop = true;
            targetRing.positionCount = 24;
            targetRing.startWidth = 0.08f;
            targetRing.endWidth = 0.08f;
            targetRing.useWorldSpace = true;
            targetRing.material = mat;
            targetRing.startColor = new Color(0.2f, 1f, 0.6f, 0.9f);
            targetRing.endColor = new Color(0.2f, 1f, 0.6f, 0.9f);
            targetRing.enabled = false;
        }

        private void DrawRing(LineRenderer lr, Vector2 center, float radius)
        {
            int segments = lr.positionCount;
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                lr.SetPosition(i, new Vector3(center.x + Mathf.Cos(angle) * radius, center.y + Mathf.Sin(angle) * radius, -0.2f));
            }
        }
    }
}