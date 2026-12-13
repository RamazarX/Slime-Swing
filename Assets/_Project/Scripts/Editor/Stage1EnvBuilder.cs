using UnityEditor;
using UnityEngine;
using SlimeSwing.Environment;

namespace SlimeSwing.EditorTools
{
    public static class Stage1EnvBuilder
    {
        public static GameObject CreateHookPrefab(string folder, Material matPin, Material matRing, Material matTarget)
        {
            var go = new GameObject("HookPoint");
            go.layer = LayerMask.NameToLayer("Hook");
            go.AddComponent<CircleCollider2D>().isTrigger = true;
            go.AddComponent<HookPoint>();
            var vis = new GameObject("Visual");
            vis.transform.SetParent(go.transform, false);

            CreatePrim(vis.transform, "CenterPin", PrimitiveType.Cylinder, new Vector3(0.4f, 0.5f, 0.4f), Quaternion.Euler(90f, 0f, 0f), matPin);
            CreatePrim(vis.transform, "OuterRing", PrimitiveType.Cylinder, new Vector3(1.0f, 0.08f, 1.0f), Quaternion.Euler(90f, 0f, 0f), matRing);
            CreatePrim(vis.transform, "TargetIndicator", PrimitiveType.Cylinder, new Vector3(1.4f, 0.04f, 1.4f), Quaternion.Euler(90f, 0f, 0f), matTarget).SetActive(false);

            var res = PrefabUtility.SaveAsPrefabAsset(go, folder + "/HookPoint.prefab");
            Object.DestroyImmediate(go);
            return res;
        }

        public static GameObject CreatePlatformPrefab(string folder, Material matPlatform)
        {
            var go = new GameObject("Platform");
            go.layer = LayerMask.NameToLayer("Ground");
            go.AddComponent<BoxCollider2D>().size = new Vector2(6f, 1f);
            CreatePrim(go.transform, "Visual", PrimitiveType.Cube, new Vector3(6f, 1f, 3f), Quaternion.identity, matPlatform);
            var res = PrefabUtility.SaveAsPrefabAsset(go, folder + "/Platform.prefab");
            Object.DestroyImmediate(go);
            return res;
        }

        public static GameObject CreateAcidPrefab(string folder, Material matAcid)
        {
            var go = new GameObject("AcidPit");
            go.layer = LayerMask.NameToLayer("Hazard");
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(100f, 4f);
            go.AddComponent<DeathZone>();
            CreatePrim(go.transform, "Visual", PrimitiveType.Cube, new Vector3(100f, 4f, 8f), Quaternion.identity, matAcid);
            var res = PrefabUtility.SaveAsPrefabAsset(go, folder + "/AcidPit.prefab");
            Object.DestroyImmediate(go);
            return res;
        }

        public static GameObject CreatePortalPrefab(string folder, Material matPortal)
        {
            var go = new GameObject("ExitPortal");
            go.AddComponent<CircleCollider2D>().isTrigger = true;
            go.AddComponent<ExitPortal>();
            CreatePrim(go.transform, "Visual", PrimitiveType.Cylinder, new Vector3(2.0f, 0.1f, 2.0f), Quaternion.Euler(90f, 0f, 0f), matPortal);
            var res = PrefabUtility.SaveAsPrefabAsset(go, folder + "/ExitPortal.prefab");
            Object.DestroyImmediate(go);
            return res;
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
