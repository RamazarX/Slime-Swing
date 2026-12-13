using System.IO;
using UnityEngine;
using UnityEditor;
using SlimeSwing.Environment;

namespace SlimeSwing.Editor
{
    public static class LabVisualsBuilder
    {
        private const string TEX_DIR = "Assets/_Project/Art/Textures";

        public static void ApplyLabVisuals()
        {
            UpgradePlatforms();
            UpgradeAcid();
            UpgradeSaws();
            UpgradeLasers();
            UpgradeExitPortal();
            LabDecorBuilder.BuildLabDecor();
        }

       // === 1. ПЛАТФОРМЫ -> ЛАБОРАТОРНЫЕ СТОЛЫ ===
        private static void UpgradePlatforms()
        {
            Texture2D stripeTex = GetOrCreateHazardStripeTexture();
            Material tableMat = CreateURPMaterial(new Color(0.16f, 0.19f, 0.24f), 0.3f, 0.55f);
            Material legMat = CreateURPMaterial(new Color(0.1f, 0.12f, 0.16f), 0.7f, 0.4f);
            Material stripeMat = CreateURPMaterial(Color.white, 0.1f, 0.3f);
            stripeMat.mainTexture = stripeTex;
            stripeMat.mainTextureScale = new Vector2(6f, 1f);

            var allObjects = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
                        foreach (var obj in allObjects)
            {
                if (obj == null) continue;
                if (!obj.name.StartsWith("Platform")) continue;

                // Чистим старый декор на корне, если он там остался
                RemoveChild(obj.transform, "HazardTrim");
                RemoveChild(obj.transform, "LegLeft");
                RemoveChild(obj.transform, "LegRight");

                // Ищем реальный меш стола (на корне или в дочернем объекте)
                var rend = obj.GetComponent<MeshRenderer>() ?? obj.GetComponentInChildren<MeshRenderer>();
                if (rend == null) continue;

                rend.sharedMaterial = tableMat;
                Transform target = rend.transform;

                RemoveChild(target, "HazardTrim");
                RemoveChild(target, "LegLeft");
                RemoveChild(target, "LegRight");

                // Жёлто-чёрная полоска по всей ширине верхнего края стола
                var trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
                trim.name = "HazardTrim";
                trim.transform.SetParent(target, false);
                trim.transform.localPosition = new Vector3(0f, 0.42f, -0.52f);
                trim.transform.localScale = new Vector3(1.01f, 0.18f, 0.08f);
                Object.DestroyImmediate(trim.GetComponent<Collider>());
                trim.GetComponent<MeshRenderer>().sharedMaterial = stripeMat;

                // Металлические опоры по краям стола
                CreateLeg(target, "LegLeft", new Vector3(-0.42f, -3.5f, 0f), legMat);
                CreateLeg(target, "LegRight", new Vector3(0.42f, -3.5f, 0f), legMat);

                EditorUtility.SetDirty(obj);
            }
        }

        private static void CreateLeg(Transform parent, string name, Vector3 localPos, Material mat)
        {
            var leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leg.name = name;
            leg.transform.SetParent(parent, false);
            leg.transform.localPosition = localPos;
            leg.transform.localScale = new Vector3(0.08f, 6f, 0.6f);
            Object.DestroyImmediate(leg.GetComponent<Collider>());
            leg.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

                // === 2. КИСЛОТА ===
        private static void UpgradeAcid()
        {
            var acid = GameObject.Find("AcidPit");
            if (acid == null) return;

            Texture2D acidTex = GetOrCreateAcidTexture();

            // Глубокий токсичный зелёный без пересвета, чтобы было видно движение волн
            Material acidMat = CreateURPMaterial(new Color(0.08f, 0.55f, 0.22f), 0f, 0.7f);
            acidMat.mainTexture = acidTex;
            acidMat.mainTextureScale = new Vector2(14f, 2f);
            acidMat.EnableKeyword("_EMISSION");
            acidMat.SetColor("_EmissionColor", new Color(0.05f, 0.35f, 0.12f));

            var rend = acid.GetComponent<MeshRenderer>();
            if (rend != null) rend.sharedMaterial = acidMat;

            if (acid.GetComponent<AcidVisualEffect>() == null)
                acid.AddComponent<AcidVisualEffect>();

            // 1. Яркая светящаяся полоса-пена по верхнему краю кислоты
            RemoveChild(acid.transform, "AcidSurfaceGlow");
            var glow = GameObject.CreatePrimitive(PrimitiveType.Cube);
            glow.name = "AcidSurfaceGlow";
            glow.transform.SetParent(acid.transform, false);
            glow.transform.localPosition = new Vector3(0f, 0.48f, -0.52f);
            glow.transform.localScale = new Vector3(1f, 0.08f, 0.1f);
            Object.DestroyImmediate(glow.GetComponent<Collider>());

            Material glowMat = CreateURPMaterial(new Color(0.45f, 1f, 0.35f), 0f, 1f);
            glowMat.EnableKeyword("_EMISSION");
            glowMat.SetColor("_EmissionColor", new Color(0.35f, 1f, 0.25f) * 2.2f);
            glow.GetComponent<MeshRenderer>().sharedMaterial = glowMat;

            // 2. Булькающие пузырьки (компенсируем масштаб родителя, чтобы были круглыми)
            RemoveChild(acid.transform, "AcidBubbles");
            var psObj = new GameObject("AcidBubbles");
            psObj.transform.SetParent(acid.transform, false);
            psObj.transform.localPosition = new Vector3(0f, 0.45f, -0.6f);

            Vector3 pScale = acid.transform.localScale;
            psObj.transform.localScale = new Vector3(
                pScale.x != 0 ? 1f / pScale.x : 1f,
                pScale.y != 0 ? 1f / pScale.y : 1f,
                pScale.z != 0 ? 1f / pScale.z : 1f
            );

            var ps = psObj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.42f);
            main.startColor = new Color(0.55f, 1f, 0.4f, 0.9f);
            main.gravityModifier = -0.1f;

            // Пузырьки плавно увеличиваются и лопаются
            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(0.8f, 1.1f), new Keyframe(1f, 0f));
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var emission = ps.emission;
            emission.rateOverTime = 35f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(Mathf.Abs(pScale.x), 0.1f, 0.2f);

            var psRend = psObj.GetComponent<ParticleSystemRenderer>();
            psRend.renderMode = ParticleSystemRenderMode.Mesh;
            psRend.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            psRend.sharedMaterial = glowMat;

            EditorUtility.SetDirty(acid);
        }

        // === 3. ПИЛЫ -> ЗУБЧАТЫЙ ДИСК ===
        private static void UpgradeSaws()
        {
            Mesh sawMesh = CreateSawbladeMesh(12, 0.55f, 0.38f, 0.12f);
            Material bladeMat = CreateURPMaterial(new Color(0.75f, 0.78f, 0.84f), 0.85f, 0.7f);
            Material hubMat = CreateURPMaterial(new Color(1f, 0.15f, 0.2f), 0.2f, 0.6f);
            hubMat.EnableKeyword("_EMISSION");
            hubMat.SetColor("_EmissionColor", new Color(1f, 0.15f, 0.2f) * 2.5f);

            var saws = Object.FindObjectsByType<SawHazard>(FindObjectsSortMode.None);
            foreach (var saw in saws)
            {
                var mf = saw.GetComponent<MeshFilter>();
                if (mf != null) mf.sharedMesh = sawMesh;

                var mr = saw.GetComponent<MeshRenderer>();
                if (mr != null) mr.sharedMaterial = bladeMat;

                saw.transform.localScale = new Vector3(1.6f, 1.6f, 1f);

                RemoveChild(saw.transform, "SawHub");
                var hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                hub.name = "SawHub";
                hub.transform.SetParent(saw.transform, false);
                hub.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                hub.transform.localScale = new Vector3(0.32f, 0.12f, 0.32f);
                Object.DestroyImmediate(hub.GetComponent<Collider>());
                hub.GetComponent<MeshRenderer>().sharedMaterial = hubMat;

                EditorUtility.SetDirty(saw.gameObject);
            }
        }

        // === 4. ЛАЗЕРЫ -> ИЗЛУЧАТЕЛИ + ЛУЧ ===
        private static void UpgradeLasers()
        {
            Material emitterMat = CreateURPMaterial(new Color(0.22f, 0.25f, 0.32f), 0.8f, 0.5f);
            Material beamMat = CreateURPMaterial(new Color(0.2f, 0.95f, 1f), 0f, 1f);
            beamMat.EnableKeyword("_EMISSION");
            beamMat.SetColor("_EmissionColor", new Color(0.15f, 0.9f, 1f) * 4f);

            var lasers = Object.FindObjectsByType<LaserHazard>(FindObjectsSortMode.None);
            foreach (var laser in lasers)
            {
                // Отключаем старый рендерер на корне, чтобы луч был отдельным дочерним объектом
                var rootRend = laser.GetComponent<MeshRenderer>();
                if (rootRend != null) rootRend.enabled = false;

                RemoveChild(laser.transform, "BeamVisual");
                RemoveChild(laser.transform, "EmitterTop");
                RemoveChild(laser.transform, "EmitterBottom");

                // Луч
                var beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                beam.name = "BeamVisual";
                beam.transform.SetParent(laser.transform, false);
                beam.transform.localPosition = Vector3.zero;
                beam.transform.localScale = new Vector3(0.7f, 0.96f, 0.7f);
                Object.DestroyImmediate(beam.GetComponent<Collider>());
                beam.GetComponent<MeshRenderer>().sharedMaterial = beamMat;

                // Верхний и нижний корпуса излучателей
                CreateEmitter(laser.transform, "EmitterTop", new Vector3(0f, 1f, 0f), emitterMat);
                CreateEmitter(laser.transform, "EmitterBottom", new Vector3(0f, -1f, 0f), emitterMat);

                laser.SetBeamVisual(beam);
                EditorUtility.SetDirty(laser.gameObject);
            }
        }

        private static void CreateEmitter(Transform parent, string name, Vector3 localPos, Material mat)
        {
            var em = GameObject.CreatePrimitive(PrimitiveType.Cube);
            em.name = name;
            em.transform.SetParent(parent, false);
            em.transform.localPosition = localPos;
            em.transform.localScale = new Vector3(2.8f, 0.12f, 2.8f);
            Object.DestroyImmediate(em.GetComponent<Collider>());
            em.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        // === ХЕЛПЕРЫ ===
        private static Material CreateURPMaterial(Color color, float metallic, float smoothness)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = color;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            return mat;
        }

        private static void RemoveChild(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null) Object.DestroyImmediate(child.gameObject);
        }

        private static Mesh CreateSawbladeMesh(int teeth, float outerR, float innerR, float thickness)
        {
            int ringVerts = teeth * 2;
            Mesh mesh = new Mesh { name = "ProceduralSawblade" };
            Vector3[] verts = new Vector3[ringVerts * 2 + 2];
            float halfZ = thickness * 0.5f;

            verts[0] = new Vector3(0, 0, -halfZ);
            verts[1] = new Vector3(0, 0, halfZ);

            for (int i = 0; i < ringVerts; i++)
            {
                float angle = i * Mathf.PI * 2f / ringVerts;
                float r = (i % 2 == 0) ? outerR : innerR;
                float x = Mathf.Cos(angle) * r;
                float y = Mathf.Sin(angle) * r;
                verts[2 + i] = new Vector3(x, y, -halfZ);
                verts[2 + ringVerts + i] = new Vector3(x, y, halfZ);
            }

            int[] tris = new int[ringVerts * 12];
            int t = 0;
            for (int i = 0; i < ringVerts; i++)
            {
                int next = (i + 1) % ringVerts;
                int f0 = 2 + i, f1 = 2 + next;
                int b0 = 2 + ringVerts + i, b1 = 2 + ringVerts + next;

                // Передняя грань
                tris[t++] = 0; tris[t++] = f1; tris[t++] = f0;
                // Задняя грань
                tris[t++] = 1; tris[t++] = b0; tris[t++] = b1;
                // Боковая грань зубца
                tris[t++] = f0; tris[t++] = f1; tris[t++] = b1;
                tris[t++] = f0; tris[t++] = b1; tris[t++] = b0;
            }

            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            return mesh;
        }

        private static Texture2D GetOrCreateHazardStripeTexture()
        {
            string path = TEX_DIR + "/HazardStripe.png";
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null) return existing;

            if (!Directory.Exists(TEX_DIR)) Directory.CreateDirectory(TEX_DIR);
            Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            Color yellow = new Color(0.95f, 0.78f, 0.1f);
            Color dark = new Color(0.1f, 0.11f, 0.14f);

            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                    tex.SetPixel(x, y, (((x + y) / 16) % 2 == 0) ? yellow : dark);

            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.Refresh();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D GetOrCreateAcidTexture()
        {
            string path = TEX_DIR + "/AcidSurface.png";
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null) return existing;

            if (!Directory.Exists(TEX_DIR)) Directory.CreateDirectory(TEX_DIR);
            Texture2D tex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            Color c1 = new Color(0.12f, 0.85f, 0.28f);
            Color c2 = new Color(0.35f, 1f, 0.45f);

            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    float wave = Mathf.Sin(x * 0.15f + Mathf.Sin(y * 0.1f) * 2f) * 0.5f + 0.5f;
                    tex.SetPixel(x, y, Color.Lerp(c1, c2, wave));
                }
            }

            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.Refresh();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
                // === 5. ФИНИШ -> ЛАБОРАТОРНЫЙ ПОРТАЛ ===
        private static void UpgradeExitPortal()
        {
            var portal = GameObject.Find("ExitPortal");
            if (portal == null) return;

            // Скрываем базовый примитив на корне, коллайдер и логика остаются нетронутыми
            foreach (var r in portal.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.gameObject.name.StartsWith("Portal")) continue;
                r.enabled = false;
            }

            RemoveChild(portal.transform, "PortalFrame");
            RemoveChild(portal.transform, "PortalOuterRing");
            RemoveChild(portal.transform, "PortalInnerRing");
            RemoveChild(portal.transform, "PortalCore");
            RemoveChild(portal.transform, "PortalSparks");

            Material frameMat = CreateURPMaterial(new Color(0.18f, 0.21f, 0.28f), 0.85f, 0.6f);

            Material outerNeonMat = CreateURPMaterial(new Color(0.15f, 1f, 0.55f), 0f, 0.9f);
            outerNeonMat.EnableKeyword("_EMISSION");
            outerNeonMat.SetColor("_EmissionColor", new Color(0.15f, 1f, 0.55f) * 3f);

            Material innerNeonMat = CreateURPMaterial(new Color(0.2f, 0.9f, 1f), 0f, 0.9f);
            innerNeonMat.EnableKeyword("_EMISSION");
            innerNeonMat.SetColor("_EmissionColor", new Color(0.2f, 0.9f, 1f) * 3.5f);

            Material coreMat = CreateURPMaterial(new Color(0.1f, 0.85f, 0.65f), 0f, 1f);
            coreMat.EnableKeyword("_EMISSION");
            coreMat.SetColor("_EmissionColor", new Color(0.1f, 0.95f, 0.7f) * 2.2f);

            // 1. Внешний металлический корпус
            var frame = CreateRingObject(portal.transform, "PortalFrame", CreateRingMesh(24, 1.35f, 1.05f, 0.28f), frameMat, 0f);

            // 2. Вращающееся зелёное неоновое кольцо (8-угольное для заметного вращения)
            var outerRing = CreateRingObject(portal.transform, "PortalOuterRing", CreateRingMesh(8, 1.08f, 0.92f, 0.14f), outerNeonMat, -0.08f);

            // 3. Внутреннее голубое кольцо (6-угольное, крутится в обратную сторону)
            var innerRing = CreateRingObject(portal.transform, "PortalInnerRing", CreateRingMesh(6, 0.85f, 0.72f, 0.1f), innerNeonMat, -0.14f);

            // 4. Светящееся ядро портала
            var core = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            core.name = "PortalCore";
            core.transform.SetParent(portal.transform, false);
            core.transform.localPosition = new Vector3(0f, 0f, 0.05f);
            core.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            core.transform.localScale = new Vector3(1.55f, 0.04f, 1.55f);
            Object.DestroyImmediate(core.GetComponent<Collider>());
            core.GetComponent<MeshRenderer>().sharedMaterial = coreMat;

            // 5. Искры вокруг портала
            var psObj = new GameObject("PortalSparks");
            psObj.transform.SetParent(portal.transform, false);
            psObj.transform.localPosition = new Vector3(0f, 0f, -0.25f);

            var ps = psObj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 1.1f;
            main.startSpeed = 1.4f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
            main.startColor = new Color(0.3f, 1f, 0.75f, 0.95f);

            var emission = ps.emission;
            emission.rateOverTime = 24f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 1.05f;

            var psRend = psObj.GetComponent<ParticleSystemRenderer>();
            psRend.sharedMaterial = new Material(Shader.Find("Particles/Standard Unlit"));
            psRend.sharedMaterial.color = new Color(0.3f, 1f, 0.8f, 1f);

            // Подключаем анимацию
            var anim = portal.GetComponent<ExitPortalVisual>() ?? portal.AddComponent<ExitPortalVisual>();
            anim.Setup(outerRing.transform, innerRing.transform, core.transform);

            EditorUtility.SetDirty(portal);
        }

        private static GameObject CreateRingObject(Transform parent, string name, Mesh mesh, Material mat, float localZ)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, 0f, localZ);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private static Mesh CreateRingMesh(int segments, float outerR, float innerR, float thickness)
        {
            Mesh mesh = new Mesh { name = $"ProceduralRing_{segments}" };
            int vCount = segments * 4;
            Vector3[] verts = new Vector3[vCount];
            float hz = thickness * 0.5f;

            for (int i = 0; i < segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                float c = Mathf.Cos(a), s = Mathf.Sin(a);
                int idx = i * 4;
                verts[idx + 0] = new Vector3(c * outerR, s * outerR, -hz);
                verts[idx + 1] = new Vector3(c * innerR, s * innerR, -hz);
                verts[idx + 2] = new Vector3(c * outerR, s * outerR, hz);
                verts[idx + 3] = new Vector3(c * innerR, s * innerR, hz);
            }

            int[] tris = new int[segments * 24];
            int t = 0;
            for (int i = 0; i < segments; i++)
            {
                int cur = i * 4;
                int nxt = ((i + 1) % segments) * 4;

                // Передняя грань
                tris[t++] = cur + 0; tris[t++] = cur + 1; tris[t++] = nxt + 1;
                tris[t++] = cur + 0; tris[t++] = nxt + 1; tris[t++] = nxt + 0;
                // Задняя грань
                tris[t++] = cur + 2; tris[t++] = nxt + 3; tris[t++] = cur + 3;
                tris[t++] = cur + 2; tris[t++] = nxt + 2; tris[t++] = nxt + 3;
                // Внешний обод
                tris[t++] = cur + 0; tris[t++] = nxt + 0; tris[t++] = nxt + 2;
                tris[t++] = cur + 0; tris[t++] = nxt + 2; tris[t++] = cur + 2;
                // Внутренний обод
                tris[t++] = cur + 1; tris[t++] = cur + 3; tris[t++] = nxt + 3;
                tris[t++] = cur + 1; tris[t++] = nxt + 3; tris[t++] = nxt + 1;
            }

            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            return mesh;
        }

    }
}
