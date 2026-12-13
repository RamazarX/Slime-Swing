using UnityEngine;
using UnityEditor;

namespace SlimeSwing.Editor
{
    public static class Stage2SetupWorker
    {
        public static void RunSetup()
        {
            Debug.Log("[Stage2SetupWorker] Starting Stage 2.1 setup...");
            
            var cam = UnityEngine.Camera.main;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.05f, 0.066f, 0.09f);
                var urpData = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                if (urpData != null) urpData.renderPostProcessing = true;
                EditorUtility.SetDirty(cam.gameObject);
            }

            var volObj = GameObject.Find("Global Volume");
            if (volObj == null) volObj = new GameObject("Global Volume");
            var volume = GetOrAdd<UnityEngine.Rendering.Volume>(volObj);
            volume.isGlobal = true;
            if (volume.profile == null)
            {
                volume.profile = ScriptableObject.CreateInstance<UnityEngine.Rendering.VolumeProfile>();
                volume.profile.name = "Stage2_VolumeProfile";
            }
            if (!volume.profile.TryGet<UnityEngine.Rendering.Universal.Bloom>(out var bloom))
                bloom = volume.profile.Add<UnityEngine.Rendering.Universal.Bloom>(true);
            bloom.active = true;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 1.2f;
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 1.0f;
            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.7f;

            if (!volume.profile.TryGet<UnityEngine.Rendering.Universal.Vignette>(out var vignette))
                vignette = volume.profile.Add<UnityEngine.Rendering.Universal.Vignette>(true);
            vignette.active = true;
            vignette.intensity.overrideState = true;
            vignette.intensity.value = 0.35f;
            vignette.smoothness.overrideState = true;
            vignette.smoothness.value = 0.6f;
            EditorUtility.SetDirty(volObj);

            var es = Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
            if (es == null)
            {
                var esObj = new GameObject("EventSystem");
                esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }
            else if (es.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>() == null)
            {
                var old = es.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
                if (old != null) Object.DestroyImmediate(old);
                es.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }

            var canvasObj = GameObject.Find("Canvas");
            if (canvasObj == null) canvasObj = new GameObject("Canvas");
            var canvas = GetOrAdd<Canvas>(canvasObj);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = GetOrAdd<UnityEngine.UI.CanvasScaler>(canvasObj);
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            GetOrAdd<UnityEngine.UI.GraphicRaycaster>(canvasObj);
            var uiManager = GetOrAdd<SlimeSwing.UI.UIManager>(canvasObj);
            var gmObj = GameObject.Find("GameManager");
            if (gmObj != null) GetOrAdd<SlimeSwing.Core.SkinManager>(gmObj);
            if (gmObj != null) GetOrAdd<SlimeSwing.Core.SlimePassManager>(gmObj);
            if (gmObj != null) GetOrAdd<SlimeSwing.Core.LevelManager>(gmObj);

            CreateTestLaser("Laser_1", new Vector3(8f, 1f, 0f));
            CreateTestSaw("Saw_1", new Vector3(14f, 0.5f, 0f));

            Stage2SetupUIBuilder.BuildUI(canvasObj.transform, uiManager);
            UIStyleGenerator.ApplyModernStyle(canvasObj.transform);
            LabVisualsBuilder.ApplyLabVisuals();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[Stage2SetupWorker] Stage 2.1 setup completed successfully!");
        }

        private static T GetOrAdd<T>(GameObject obj) where T : Component
        {
            T comp = obj.GetComponent<T>();
            if (comp == null) comp = obj.AddComponent<T>();
            return comp;
        }
    
        private static void CreateTestLaser(string name, Vector3 pos)
        {
            var existing = GameObject.Find(name);
            if (existing != null) Object.DestroyImmediate(existing);

            var obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            obj.name = name;
            obj.transform.position = pos;
            obj.transform.localScale = new Vector3(0.22f, 3.2f, 0.22f);
            Object.DestroyImmediate(obj.GetComponent<Collider>());

            var col = obj.AddComponent<BoxCollider2D>();
            col.isTrigger = true;

            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(0.2f, 0.9f, 1f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.2f, 0.9f, 1f) * 3f);
            obj.GetComponent<MeshRenderer>().sharedMaterial = mat;

            obj.AddComponent<SlimeSwing.Environment.LaserHazard>();
        }

        private static void CreateTestSaw(string name, Vector3 pos)
        {
            var existing = GameObject.Find(name);
            if (existing != null) Object.DestroyImmediate(existing);

            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.position = pos;
            obj.transform.localScale = new Vector3(1.4f, 1.4f, 0.3f);
            Object.DestroyImmediate(obj.GetComponent<Collider>());

            var col = obj.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.65f;

            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(0.45f, 0.48f, 0.55f);
            obj.GetComponent<MeshRenderer>().sharedMaterial = mat;

            obj.AddComponent<SlimeSwing.Environment.SawHazard>();
        }
    }
}
