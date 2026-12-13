using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using SlimeSwing.UI;

namespace SlimeSwing.Editor
{
    public static class Stage2SetupMenuBuilder
    {
        public static GameObject BuildMainMenu(Transform canvasTransform, UIManager uiManager)
        {
            Transform existing = canvasTransform.Find("MainMenuPanel");
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            GameObject root = CreatePanel(canvasTransform, "MainMenuPanel", Color.clear);
            var bgRaw = root.AddComponent<RawImage>();

            Texture2D menuTex = null;
            string[] guids = AssetDatabase.FindAssets("MenuBG", new[] { "Assets/_Project/Art/UI" });
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                menuTex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }

            if (menuTex != null)
            {
                bgRaw.texture = menuTex;
                bgRaw.color = new Color(0.8f, 0.8f, 0.85f, 1f);
            }
            else
            {
                Debug.LogWarning("[MenuBuilder] MenuBG не найден в Assets/_Project/Art/UI!");
                bgRaw.color = new Color(0.06f, 0.08f, 0.14f, 1f);
            }

            var menuCtrl = root.AddComponent<MainMenuController>();

            // === 1. TOP BAR ===
            GameObject topBar = CreateBox(root.transform, "TopBar", new Color(0.08f, 0.11f, 0.18f, 0.95f),
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 110f));

            Button profileBtn = CreateButton(topBar.transform, "ProfileBtn", "PROFILE", new Color(0.2f, 0.55f, 0.9f),
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(30f, 0f), new Vector2(180f, 70f));

            // Блок монет по центру сверху
            GameObject coinsBox = CreateBox(topBar.transform, "CoinsBox", new Color(0.14f, 0.18f, 0.28f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(280f, 68f));
            TextMeshProUGUI coinsText = CreateText(coinsBox.transform, "CoinsValue", "0", 36, new Color(1f, 0.85f, 0.2f),
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(-20f, 0f), Vector2.zero, TextAlignmentOptions.Center);
            Button addCoinsBtn = CreateButton(coinsBox.transform, "AddCoinsBtn", "+", new Color(0.15f, 0.78f, 0.35f),
                new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-8f, 0f), new Vector2(54f, 54f));

            Button settingsBtn = CreateButton(topBar.transform, "SettingsBtn", "SET", new Color(0.28f, 0.32f, 0.42f),
                new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-30f, 0f), new Vector2(110f, 70f));

            // === 2. CENTER TABS ===
            GameObject homeTab = CreatePanel(root.transform, "HomeTab", Color.clear);

            // Заголовок строго по центру сверху — белый с контрастной тенью
            TextMeshProUGUI titleTxt = CreateText(homeTab.transform, "Title", "SLIME SWING", 92, Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 175f), new Vector2(800f, 110f), TextAlignmentOptions.Center);
            var titleShadow = titleTxt.gameObject.AddComponent<Shadow>();
            titleShadow.effectColor = new Color(0f, 0.08f, 0.1f, 0.85f);
            titleShadow.effectDistance = new Vector2(0f, -6f);

            // Компактная полупрозрачная карточка уровня по центру
            GameObject levelCard = CreateBox(homeTab.transform, "LevelCard", new Color(0.07f, 0.11f, 0.18f, 0.88f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 35f), new Vector2(360f, 125f));

            TextMeshProUGUI levelCardText = CreateText(levelCard.transform, "LevelLabel", "LEVEL 1\nLAB ESCAPE", 34, new Color(0.85f, 0.95f, 1f),
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, TextAlignmentOptions.Center);

            // Контрастная оранжевая кнопка ИГРАТЬ снизу по центру
            Button playBtn = CreateButton(homeTab.transform, "PlayButton", "PLAY", new Color(1f, 0.52f, 0.08f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -110f), new Vector2(360f, 95f));
            playBtn.GetComponentInChildren<TextMeshProUGUI>().fontSize = 40;
            var playOutline = playBtn.gameObject.AddComponent<Outline>();
            playOutline.effectColor = new Color(0.05f, 0.08f, 0.12f, 0.95f);
            playOutline.effectDistance = new Vector2(4f, -4f);

            // Заглушки для вкладок Shop, Levels, Pass
            GameObject shopTab = BuildShopTab(root.transform);
            GameObject levelsTab = BuildLevelsTab(root.transform, playBtn);
            GameObject passTab = BuildPassTab(root.transform);

            // === 3. BOTTOM NAVIGATION BAR ===
            GameObject bottomBar = CreateBox(root.transform, "BottomBar", new Color(0.08f, 0.11f, 0.18f, 0.95f),
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 110f));

            Button navShop = CreateButton(bottomBar.transform, "NavShop", "SHOP", new Color(0.22f, 0.26f, 0.36f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-360f, 0f), new Vector2(210f, 75f));
            Button navHome = CreateButton(bottomBar.transform, "NavHome", "HOME", new Color(0.2f, 0.55f, 0.9f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-120f, 0f), new Vector2(210f, 75f));
            Button navLevels = CreateButton(bottomBar.transform, "NavLevels", "LEVELS", new Color(0.22f, 0.26f, 0.36f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(120f, 0f), new Vector2(210f, 75f));
            Button navPass = CreateButton(bottomBar.transform, "NavPass", "PASS", new Color(0.55f, 0.25f, 0.85f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(360f, 0f), new Vector2(210f, 75f));

            // === 4. POPUP: SETTINGS ===
            GameObject settingsPopup = CreatePanel(root.transform, "SettingsPopup", new Color(0f, 0f, 0f, 0.72f));
            GameObject setBox = CreateBox(settingsPopup.transform, "Box", new Color(0.11f, 0.14f, 0.22f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(640f, 540f));
            CreateText(setBox.transform, "Header", "SETTINGS", 46, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -25f), new Vector2(400f, 60f), TextAlignmentOptions.Center)
                .gameObject.AddComponent<LocalizedText>().SetKey("SETTINGS");
            Button closeSet = CreateButton(setBox.transform, "CloseBtn", "X", new Color(0.85f, 0.22f, 0.25f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-15f, -15f), new Vector2(60f, 60f));
            Button soundBtn = CreateButton(setBox.transform, "SoundBtn", "SOUND\nON", new Color(0.18f, 0.78f, 0.35f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-180f, 20f), new Vector2(150f, 120f));
            Button vibroBtn = CreateButton(setBox.transform, "VibroBtn", "VIBRO\nON", new Color(0.18f, 0.78f, 0.35f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(150f, 120f));
            Button musicBtn = CreateButton(setBox.transform, "MusicBtn", "MUSIC\nON", new Color(0.18f, 0.78f, 0.35f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(180f, 20f), new Vector2(150f, 120f));
            Button resetBtn = CreateButton(setBox.transform, "ResetBtn", "Reset Progress", new Color(0.75f, 0.25f, 0.25f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(300f, 65f));
            resetBtn.GetComponentInChildren<TextMeshProUGUI>().gameObject.AddComponent<LocalizedText>().SetKey("RESET_PROGRESS");
            Button langBtn = CreateButton(setBox.transform, "LangBtn", "ЯЗЫК: RU", new Color(0.2f, 0.55f, 0.9f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(300f, 65f));
            settingsPopup.SetActive(false);

            // === 5. POPUP: PROFILE ===
            GameObject profilePopup = CreatePanel(root.transform, "ProfilePopup", new Color(0f, 0f, 0f, 0.72f));
            GameObject profBox = CreateBox(profilePopup.transform, "Box", new Color(0.11f, 0.14f, 0.22f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 420f));
            TextMeshProUGUI profHeader = CreateText(profBox.transform, "Header", "PROFILE", 46, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -25f), new Vector2(400f, 60f), TextAlignmentOptions.Center);
            profHeader.gameObject.AddComponent<LocalizedText>().SetKey("PROFILE_TITLE");
            Button closeProf = CreateButton(profBox.transform, "CloseBtn", "X", new Color(0.85f, 0.22f, 0.25f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-15f, -15f), new Vector2(60f, 60f));
            TextMeshProUGUI statsText = CreateText(profBox.transform, "StatsText", "Stats...", 32, Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(520f, 260f), TextAlignmentOptions.Center);
            profilePopup.SetActive(false);

            // Привязки
            menuCtrl.SetTopBar(coinsText, profileBtn, settingsBtn, addCoinsBtn);
            menuCtrl.SetTabs(homeTab, shopTab, levelsTab, passTab);
            menuCtrl.SetNavButtons(navShop, navHome, navLevels, navPass);
            menuCtrl.SetSettingsPopup(settingsPopup, closeSet, soundBtn, vibroBtn, musicBtn, langBtn, resetBtn);
            menuCtrl.SetProfilePopup(profilePopup, closeProf, statsText);
            menuCtrl.SetLevelCardText(levelCardText);


            // Локализация кнопок меню
            playBtn.GetComponentInChildren<TextMeshProUGUI>().gameObject.AddComponent<LocalizedText>().SetKey("PLAY");
            navShop.GetComponentInChildren<TextMeshProUGUI>().gameObject.AddComponent<LocalizedText>().SetKey("SHOP");
            navHome.GetComponentInChildren<TextMeshProUGUI>().gameObject.AddComponent<LocalizedText>().SetKey("HOME");
            navLevels.GetComponentInChildren<TextMeshProUGUI>().gameObject.AddComponent<LocalizedText>().SetKey("LEVELS");
            navPass.GetComponentInChildren<TextMeshProUGUI>().gameObject.AddComponent<LocalizedText>().SetKey("PASS");
            profileBtn.GetComponentInChildren<TextMeshProUGUI>().gameObject.AddComponent<LocalizedText>().SetKey("PROFILE");
            settingsBtn.GetComponentInChildren<TextMeshProUGUI>().gameObject.AddComponent<LocalizedText>().SetKey("SET");


            uiManager.SetMainMenuPanel(root);
            uiManager.SetPlayButton(playBtn);
            EditorUtility.SetDirty(menuCtrl);
            return root;
        }

        private static GameObject CreatePlaceholderTab(Transform parent, string name, string text)
        {
            GameObject tab = CreatePanel(parent, name, Color.clear);
            CreateText(tab.transform, "Label", text, 46, new Color(0.75f, 0.8f, 0.9f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900f, 200f), TextAlignmentOptions.Center);
            tab.SetActive(false);
            return tab;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            if (color.a > 0f) go.AddComponent<Image>().color = color;
            return go;
        }

        private static GameObject CreateBox(Transform parent, string name, Color color,
            Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = aMin; r.anchorMax = aMax; r.pivot = pivot;
            r.anchoredPosition = pos; r.sizeDelta = size;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string content, float fontSize, Color color,
            Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size, TextAlignmentOptions align)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = aMin; r.anchorMax = aMax; r.pivot = pivot;
            r.anchoredPosition = pos; r.sizeDelta = size;
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = content; tmp.fontSize = fontSize; tmp.color = color;
            tmp.alignment = align; tmp.fontStyle = FontStyles.Bold;
            return tmp;
        }

        private static Button CreateButton(Transform parent, string name, string label, Color bgColor,
            Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            GameObject go = CreateBox(parent, name, bgColor, aMin, aMax, pivot, pos, size);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();
            CreateText(go.transform, "Text", label, 28, Color.white,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, TextAlignmentOptions.Center);
            return btn;
        }
        private static GameObject BuildShopTab(Transform parent)
        {
            GameObject tab = CreatePanel(parent, "ShopTab", Color.clear);
            var ctrl = tab.AddComponent<ShopUIController>();

            CreateText(tab.transform, "BoostersHeader", "BOOSTERS", 36, new Color(0.8f, 0.9f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(400f, 50f), TextAlignmentOptions.Center)
                .gameObject.AddComponent<LocalizedText>().SetKey("BOOSTERS");

            Button shd = CreateButton(tab.transform, "BuyShield", "SHIELD\nBUY 150", new Color(0.15f, 0.65f, 0.35f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-280f, 140f), new Vector2(240f, 110f));
            Button tng = CreateButton(tab.transform, "BuyTongue", "TONGUE\nBUY 150", new Color(0.8f, 0.22f, 0.3f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 140f), new Vector2(240f, 110f));
            Button grv = CreateButton(tab.transform, "BuyGravity", "GRAVITY\nBUY 150", new Color(0.22f, 0.45f, 0.85f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(280f, 140f), new Vector2(240f, 110f));

            CreateText(tab.transform, "SkinsHeader", "SLIME SKINS", 36, new Color(0.8f, 0.9f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(400f, 50f), TextAlignmentOptions.Center)
                .gameObject.AddComponent<LocalizedText>().SetKey("SLIME_SKINS");

            Color[] skinColors = { new Color(0.18f, 0.72f, 0.3f), new Color(0.1f, 0.65f, 0.8f), new Color(0.85f, 0.28f, 0.12f), new Color(0.85f, 0.7f, 0.12f) };
            Button[] skinBtns = new Button[4];
            for (int i = 0; i < 4; i++)
            {
                float x = -390f + i * 260f;
                skinBtns[i] = CreateButton(tab.transform, $"SkinBtn_{i}", $"SKIN {i}", skinColors[i],
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, -95f), new Vector2(230f, 120f));
            }

            ctrl.Setup(shd, tng, grv, skinBtns);
            EditorUtility.SetDirty(ctrl);
            tab.SetActive(false);
            return tab;
        }
        private static GameObject BuildLevelsTab(Transform parent, Button playBtn)
        {
            GameObject tab = CreatePanel(parent, "LevelsTab", Color.clear);
            var ctrl = tab.AddComponent<LevelsUIController>();

            CreateText(tab.transform, "LevelsHeader", "SELECT LEVEL", 42, new Color(0.8f, 0.9f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 230f), new Vector2(500f, 60f), TextAlignmentOptions.Center)
                .gameObject.AddComponent<LocalizedText>().SetKey("SELECT_LEVEL");

            Button[] btns = new Button[6];
            for (int i = 0; i < 6; i++)
            {
                int col = i % 3;
                int row = i / 3;
                float x = -280f + col * 280f;
                float y = 85f - row * 170f;
                btns[i] = CreateButton(tab.transform, $"LevelBtn_{i + 1}", $"LEVEL {i + 1}", new Color(0.2f, 0.5f, 0.85f),
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(230f, 130f));
            }

            ctrl.Setup(btns, playBtn);
            EditorUtility.SetDirty(ctrl);
            tab.SetActive(false);
            return tab;
        }

        private static GameObject BuildPassTab(Transform parent)
        {
            GameObject tab = CreatePanel(parent, "PassTab", Color.clear);
            var ctrl = tab.AddComponent<PassUIController>();

            TextMeshProUGUI progress = CreateText(tab.transform, "PassProgress", "SLIME PASS — TOTAL WINS: 0", 40, new Color(0.95f, 0.75f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(900f, 60f), TextAlignmentOptions.Center);

            Button[] tierBtns = new Button[4];
            for (int i = 0; i < 4; i++)
            {
                float x = -390f + i * 260f;
                tierBtns[i] = CreateButton(tab.transform, $"PassTier_{i + 1}", $"TIER {i + 1}", new Color(0.35f, 0.2f, 0.55f),
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 0f), new Vector2(230f, 190f));
            }

            ctrl.Setup(progress, tierBtns);
            EditorUtility.SetDirty(ctrl);
            tab.SetActive(false);
            return tab;
        }
    }
}
