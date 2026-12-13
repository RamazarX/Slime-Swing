using UnityEngine;
using UnityEditor;
using SlimeSwing.Environment;

namespace SlimeSwing.Editor
{
    public static class LabDecorBuilder
    {
        private const string CUSTOM_BG_PATH = "Assets/_Project/Art/Textures/LabBg.png";

        public static void BuildLabDecor()
        {
            var oldBg = GameObject.Find("LabBackground");
            if (oldBg != null) Object.DestroyImmediate(oldBg);

            var oldObs = GameObject.Find("LabObstacles");
            if (oldObs != null) Object.DestroyImmediate(oldObs);

            // Создаём чистый Quad под фоновую текстуру
            var bg = GameObject.CreatePrimitive(PrimitiveType.Quad);
            bg.name = "LabBackground";
            bg.transform.position = new Vector3(12f, 2f, 8f);
            bg.transform.position = new Vector3(12f, 2f, 8f);
            bg.transform.localScale = new Vector3(96f, 27f, 1f);

            Object.DestroyImmediate(bg.GetComponent<Collider>());

            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                        Texture2D tex = null;
            string[] guids = AssetDatabase.FindAssets("LabBG t:Texture2D", new[] { "Assets/_Project/Art/Textures" });
            if (guids.Length > 0)
                tex = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guids[0]));
            if (tex != null)
            {
                mat.mainTexture = tex;
                mat.mainTextureScale = new Vector2(2f, 1f); // Повтор 2 раза без растягивания
                mat.color = new Color(0.65f, 0.65f, 0.7f);
            }
            else
            {
                mat.color = new Color(0.06f, 0.08f, 0.13f);
            }

            bg.GetComponent<MeshRenderer>().sharedMaterial = mat;
            bg.AddComponent<ParallaxBackground>();

            EditorUtility.SetDirty(bg);
        }
    }
}
