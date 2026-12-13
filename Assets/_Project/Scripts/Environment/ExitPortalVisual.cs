using UnityEngine;

namespace SlimeSwing.Environment
{
    public class ExitPortalVisual : MonoBehaviour
    {
        [SerializeField] private Transform outerRing;
        [SerializeField] private Transform innerRing;
        [SerializeField] private Transform coreVisual;
        [SerializeField] private float outerSpeed = 45f;
        [SerializeField] private float innerSpeed = -90f;
        [SerializeField] private float pulseSpeed = 3f;

        private Vector3 baseCoreScale;

        private void Start()
        {
            if (coreVisual != null) baseCoreScale = coreVisual.localScale;
        }

        private void Update()
        {
            if (outerRing != null) outerRing.Rotate(0f, 0f, outerSpeed * Time.deltaTime);
            if (innerRing != null) innerRing.Rotate(0f, 0f, innerSpeed * Time.deltaTime);

            if (coreVisual != null)
            {
                float s = 1f + Mathf.Sin(Time.time * pulseSpeed) * 0.08f;
                coreVisual.localScale = baseCoreScale * s;
            }
        }

        public void Setup(Transform outer, Transform inner, Transform core)
        {
            outerRing = outer;
            innerRing = inner;
            coreVisual = core;
        }
    }
}
