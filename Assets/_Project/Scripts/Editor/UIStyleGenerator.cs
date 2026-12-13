using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace SlimeSwing.Editor
{
    public static class UIStyleGenerator
    {
        private const string SPRITE_DIR = "Assets/_Project/Art/UI";
        private const string SPRITE_PATH = "Assets/_Project/Art/UI/RoundedRect.png";

        public static void ApplyModernStyle(Transform canvasTransform)
        {
            Sprite roundedSprite = GetOrCreateRoundedSprite();
            if (roundedSprite == null) return;

            var images = canvasTransform.GetComponentsInChildren<Image>(true);
            foreach (var img in images)
            {
                RectTransform rt = img.rectTransform;
                // Полноэкранные фоновые затемнения оставляем прямоугольными
                bool isFullScreen = rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one && rt.sizeDelta == Vector2.zero;
                if (isFullScreen) continue;

                // Верхнюю и нижнюю полоски тоже не скругляем
                if (img.gameObject.name == "TopBar" || img.gameObject.name == "BottomBar") continue;

                img.sprite = roundedSprite;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = 1.5f;

                // Кнопкам добавляем тень и лёгкую обводку для объёма
                bool isButton = img.GetComponent<Button>() != null || img.GetComponent<SlimeSwing.UI.HoldButton>() != null;
                if (isButton)
                {
                    var shadow = img.GetComponent<Shadow>() ?? img.gameObject.AddComponent<Shadow>();
                    shadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
                    shadow.effectDistance = new Vector2(0f, -6f);

                    var outline = img.GetComponent<Outline>() ?? img.gameObject.AddComponent<Outline>();
                    outline.effectColor = new Color(1f, 1f, 1f, 0.18f);
                    outline.effectDistance = new Vector2(2f, -2f);
                }

                EditorUtility.SetDirty(img.gameObject);
            }
        }

        private static Sprite GetOrCreateRoundedSprite()
        {
            Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITE_PATH);
            if (existing != null) return existing;

            if (!Directory.Exists(SPRITE_DIR)) Directory.CreateDirectory(SPRITE_DIR);

            int size = 64;
            int radius = 16;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float cx = Mathf.Clamp(x, radius, size - 1 - radius);
                    float cy = Mathf.Clamp(y, radius, size - 1 - radius);
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();

            File.WriteAllBytes(SPRITE_PATH, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.Refresh();

            var importer = AssetImporter.GetAtPath(SPRITE_PATH) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spriteBorder = new Vector4(radius, radius, radius, radius);
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(SPRITE_PATH);
        }
    }
}
