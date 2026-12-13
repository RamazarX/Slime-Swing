using UnityEditor;
using UnityEngine;

namespace SlimeSwing.EditorTools
{
    public static class Stage1SetupWizard
    {
        private const string RootFolder = "Assets/_Project";
        private const string MaterialsFolder = RootFolder + "/Art/Materials";
        private const string PrefabsFolder = RootFolder + "/Prefabs";
        private const string PlayerPrefabsFolder = PrefabsFolder + "/Player";
        private const string EnvPrefabsFolder = PrefabsFolder + "/Environment";
        private const string ScenesFolder = RootFolder + "/Scenes";

        [MenuItem("Tools/Slime Swing/Setup Stage 1")]
        public static void SetupStage1()
        {
            Debug.Log("[Stage1SetupWizard] Starting Stage 1 Setup...");
            EnsureFolders();
            SetupLayers();

            var mats = Stage1MaterialsBuilder.CreateMaterials(MaterialsFolder);

            var playerPrefab = Stage1PlayerBuilder.CreatePlayerPrefab(PlayerPrefabsFolder, mats.matSlime, mats.matEye, mats.matPupil, mats.matTongue);
            var hookPrefab = Stage1EnvBuilder.CreateHookPrefab(EnvPrefabsFolder, mats.matHookPin, mats.matHookRing, mats.matTargetRing);
            var platformPrefab = Stage1EnvBuilder.CreatePlatformPrefab(EnvPrefabsFolder, mats.matPlatform);
            var acidPrefab = Stage1EnvBuilder.CreateAcidPrefab(EnvPrefabsFolder, mats.matAcid);
            var portalPrefab = Stage1EnvBuilder.CreatePortalPrefab(EnvPrefabsFolder, mats.matPortal);

            Stage1SceneBuilder.BuildTestScene(ScenesFolder, playerPrefab, hookPrefab, platformPrefab, acidPrefab, portalPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Stage1SetupWizard] Stage 1 Setup Completed Successfully!");
        }

        private static void EnsureFolders()
        {
            CreateFolderIfMissing("Assets", "_Project");
            CreateFolderIfMissing(RootFolder, "Art");
            CreateFolderIfMissing(RootFolder + "/Art", "Materials");
            CreateFolderIfMissing(RootFolder, "Prefabs");
            CreateFolderIfMissing(PrefabsFolder, "Player");
            CreateFolderIfMissing(PrefabsFolder, "Environment");
            CreateFolderIfMissing(RootFolder, "Scenes");
        }

        private static void CreateFolderIfMissing(string parent, string folderName)
        {
            string path = parent + "/" + folderName;
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, folderName);
        }

        private static void SetupLayers()
        {
            var tagManagerAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0];
            SerializedObject tagManager = new SerializedObject(tagManagerAsset);
            SerializedProperty layersProp = tagManager.FindProperty("layers");

            SetLayerName(layersProp, 6, "Player");
            SetLayerName(layersProp, 7, "Hook");
            SetLayerName(layersProp, 8, "Ground");
            SetLayerName(layersProp, 9, "Hazard");

            tagManager.ApplyModifiedProperties();
            Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Hook"), true);
        }

        private static void SetLayerName(SerializedProperty layersProp, int index, string layerName)
        {
            SerializedProperty element = layersProp.GetArrayElementAtIndex(index);
            if (element != null && string.IsNullOrEmpty(element.stringValue)) element.stringValue = layerName;
        }
    }
}
