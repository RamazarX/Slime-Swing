using UnityEditor;
using UnityEngine;
using SlimeSwing.Player;

namespace SlimeSwing.EditorTools
{
    public static class Stage1PlayerBuilder
    {
        public static GameObject CreatePlayerPrefab(string folder, Material matSlime, Material matEye, Material matPupil, Material matTongue)
        {
            var go = new GameObject("ChameleonPlayer");
            go.layer = LayerMask.NameToLayer("Player");

            var rb = go.AddComponent<Rigidbody2D>();
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.gravityScale = 3f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            go.AddComponent<CircleCollider2D>().radius = 0.5f;

            var joint = go.AddComponent<DistanceJoint2D>();
            joint.enabled = false;
            joint.maxDistanceOnly = true;

            var line = go.AddComponent<LineRenderer>();
            line.startWidth = 0.12f;
            line.endWidth = 0.08f;
            line.material = matTongue;
            line.useWorldSpace = true;
            line.enabled = false;

            var controller = go.AddComponent<ChameleonController>();
            var grapple = go.AddComponent<TongueGrapple>();
            grapple.SetHookLayer(1 << LayerMask.NameToLayer("Hook"));

            var visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform, false);
            controller.SetVisualRoot(visual.transform);

            CreatePrim(visual.transform, "Body", PrimitiveType.Sphere, new Vector3(1.2f, 0.9f, 0.9f), Quaternion.identity, matSlime);
            CreateEye(visual.transform, "Eye_L", new Vector3(0.3f, 0.25f, 0.35f), matEye, matPupil);
            CreateEye(visual.transform, "Eye_R", new Vector3(0.3f, 0.25f, -0.35f), matEye, matPupil);

            var mouth = new GameObject("MouthAnchor");
            mouth.transform.SetParent(visual.transform, false);
            mouth.transform.localPosition = new Vector3(0.5f, 0f, 0f);
            grapple.SetMouthAnchor(mouth.transform);

            var res = PrefabUtility.SaveAsPrefabAsset(go, folder + "/ChameleonPlayer.prefab");
            Object.DestroyImmediate(go);
            return res;
        }

        private static void CreateEye(Transform parent, string name, Vector3 pos, Material matEye, Material matPupil)
        {
            var eye = CreatePrim(parent, name, PrimitiveType.Sphere, new Vector3(0.3f, 0.3f, 0.3f), Quaternion.identity, matEye);
            eye.transform.localPosition = pos;
            var pupil = CreatePrim(eye.transform, "Pupil", PrimitiveType.Sphere, new Vector3(0.5f, 0.5f, 0.5f), Quaternion.identity, matPupil);
            pupil.transform.localPosition = new Vector3(0.25f, 0f, pos.z > 0 ? 0.2f : -0.2f);
        }

        private static GameObject CreatePrim(Transform p, string n, PrimitiveType t, Vector3 s, Quaternion r, Material m)
        {
            var obj = GameObject.CreatePrimitive(t);
            obj.name = n;
            obj.transform.SetParent(p, false);
            obj.transform.localScale = s;
            obj.transform.localRotation = r;
            Object.DestroyImmediate(obj.GetComponent<Collider>());
            obj.GetComponent<MeshRenderer>().sharedMaterial = m;
            return obj;
        }
    }
}
