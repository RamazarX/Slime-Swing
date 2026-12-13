using System.IO;
using UnityEditor;
using UnityEngine;

namespace SlimeSwing.EditorTools
{
    public static class Stage1MaterialsBuilder
    {
        public static (Material matSlime, Material matEye, Material matPupil, Material matTongue, Material matHookPin, Material matHookRing, Material matTargetRing, Material matPlatform, Material matAcid, Material matPortal) CreateMaterials(string materialsFolder)
        {
            var urpShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            var matSlime = CreateMaterial(materialsFolder + "/Mat_SlimeGreen.mat", urpShader, new Color(0.2f, 0.9f, 0.3f, 0.9f), new Color(0.1f, 0.4f, 0.15f));
            var matEye = CreateMaterial(materialsFolder + "/Mat_ChameleonEye.mat", urpShader, Color.white);
            var matPupil = CreateMaterial(materialsFolder + "/Mat_ChameleonPupil.mat", urpShader, Color.black);
            var matTongue = CreateMaterial(materialsFolder + "/Mat_Tongue.mat", urpShader, new Color(1f, 0.2f, 0.6f, 1f), new Color(1f, 0.2f, 0.6f) * 2f);
            var matHookPin = CreateMaterial(materialsFolder + "/Mat_HookPin.mat", urpShader, new Color(0.3f, 0.3f, 0.35f, 1f));
            var matHookRing = CreateMaterial(materialsFolder + "/Mat_HookRing.mat", urpShader, new Color(0.1f, 0.8f, 1f, 1f), new Color(0.1f, 0.8f, 1f) * 2f);
            var matTargetRing = CreateMaterial(materialsFolder + "/Mat_TargetRing.mat", urpShader, new Color(1f, 0.9f, 0.2f, 1f), new Color(1f, 0.9f, 0.2f) * 2f);
            var matPlatform = CreateMaterial(materialsFolder + "/Mat_Platform.mat", urpShader, new Color(0.15f, 0.18f, 0.25f, 1f));
            var matAcid = CreateMaterial(materialsFolder + "/Mat_Acid.mat", urpShader, new Color(0.4f, 1f, 0.1f, 0.85f), new Color(0.4f, 1f, 0.1f) * 2.5f);
            var matPortal = CreateMaterial(materialsFolder + "/Mat_Portal.mat", urpShader, new Color(0f, 1f, 0.5f, 1f), new Color(0f, 1f, 0.5f) * 3f);

            return (matSlime, matEye, matPupil, matTongue, matHookPin, matHookRing, matTargetRing, matPlatform, matAcid, matPortal);
        }

        private static Material CreateMaterial(string path, Shader shader, Color baseColor, Color? emissionColor = null)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = shader;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
            else if (mat.HasProperty("_Color")) mat.SetColor("_Color", baseColor);

            if (emissionColor.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emissionColor.Value);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
