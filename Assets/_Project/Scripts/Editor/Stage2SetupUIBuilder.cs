using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using SlimeSwing.UI;

namespace SlimeSwing.Editor
{
    public static class Stage2SetupUIBuilder
    {
        public static void BuildUI(Transform canvasTransform, UIManager uiManager)
        {
            ClearExisting(canvasTransform, "MainMenuPanel");
            ClearExisting(canvasTransform, "HUDPanel");
            ClearExisting(canvasTransform, "LevelCompletePanel");
            ClearExisting(canvasTransform, "GameOverPanel");
            ClearExisting(canvasTransform, "RestartConfirmPanel");
            ClearExisting(canvasTransform, "PausePanel");
            ClearExisting(canvasTransform, "SaveStreakPanel");


            // 1. Main Menu Panel
            Stage2SetupMenuBuilder.BuildMainMenu(canvasTransform, uiManager);

            // 2. HUD Panel
            GameObject hudPanel = CreateFullStretchPanel(canvasTransform, "HUDPanel", Color.clear);

            TextMeshProUGUI timerText = CreateText(
                hudPanel.transform, "TimerText", "00:00.00", 48, Color.white,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(40f, -30f), new Vector2(360f, 70f), TextAlignmentOptions.Left
            );

            TextMeshProUGUI streakText = CreateText(
                hudPanel.transform, "StreakText", "STREAK: 0", 30, new Color(1f, 0.75f, 0.2f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(40f, -100f), new Vector2(750f, 45f), TextAlignmentOptions.Left
            );

            TextMeshProUGUI coinsText = CreateText(
                hudPanel.transform, "CoinsText", "COINS: 0", 36, new Color(1f, 0.9f, 0.3f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -30f), new Vector2(300f, 60f), TextAlignmentOptions.Center
            );

            // Полоска прогресса уровня (по центру сверху, под монетами)
            GameObject progRoot = new GameObject("LevelProgressRoot", typeof(RectTransform));
            progRoot.transform.SetParent(hudPanel.transform, false);
            var progRect = progRoot.GetComponent<RectTransform>();
            progRect.anchorMin = progRect.anchorMax = progRect.pivot = new Vector2(0.5f, 1f);
            progRect.anchoredPosition = new Vector2(0f, -96f);
            progRect.sizeDelta = new Vector2(360f, 24f);

            // Текст уровня слева от полоски ("1/6")
            TextMeshProUGUI lvlProgText = CreateText(progRoot.transform, "LevelNumText", "1/6", 20, new Color(0.8f, 0.9f, 1f),
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-10f, 0f), new Vector2(70f, 26f), TextAlignmentOptions.Right);

            // Тёмный фон полоски
            GameObject progBg = new GameObject("Bg", typeof(RectTransform), typeof(Image));
            progBg.transform.SetParent(progRoot.transform, false);
            var bgRect = progBg.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            progBg.GetComponent<Image>().color = new Color(0.08f, 0.12f, 0.2f, 0.85f);

            // Заполняющаяся часть (бирюзово-зелёная)
            GameObject progFill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            progFill.transform.SetParent(progBg.transform, false);
            var fillRect = progFill.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(0f, 1f);
            fillRect.offsetMin = new Vector2(0f, 3f);
            fillRect.offsetMax = new Vector2(0f, -3f);

            Image fillImg = progFill.GetComponent<Image>();
            fillImg.color = new Color(0.2f, 0.9f, 0.65f, 1f);

            Button hudPauseBtn = CreateButton(
                hudPanel.transform, "HudPauseButton", "||",
                new Color(0.15f, 0.18f, 0.25f, 0.9f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-40f, -30f), new Vector2(80f, 60f)
            );

            Button shdBtn = CreateButton(hudPanel.transform, "BtnShield", "SHD 2", new Color(0.15f, 0.72f, 0.35f, 0.9f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-240f, -30f), new Vector2(120f, 60f));
            Button tngBtn = CreateButton(hudPanel.transform, "BtnTongue", "TNG 2", new Color(0.85f, 0.2f, 0.3f, 0.9f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-375f, -30f), new Vector2(120f, 60f));
            Button grvBtn = CreateButton(hudPanel.transform, "BtnGravity", "GRV 2", new Color(0.25f, 0.45f, 0.85f, 0.9f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-510f, -30f), new Vector2(120f, 60f));

            // Мобильные кнопки управления
            CreateHoldButton(
                hudPanel.transform, "BtnLeft", "<", MobileAction.Left,
                new Color(0.15f, 0.18f, 0.25f, 0.75f),
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(50f, 50f), new Vector2(150f, 150f)
            );

            CreateHoldButton(
                hudPanel.transform, "BtnRight", ">", MobileAction.Right,
                new Color(0.15f, 0.18f, 0.25f, 0.75f),
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(230f, 50f), new Vector2(150f, 150f)
            );

            GameObject hookBtnObj = CreateHoldButton(
                hudPanel.transform, "BtnGrapple", "HOOK", MobileAction.Grapple,
                new Color(0.15f, 0.75f, 0.35f, 0.8f),
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-50f, 50f), new Vector2(180f, 180f)
            );
            AddLoc(hookBtnObj, "HOOK");

            hudPanel.SetActive(false);

            // 3. Level Complete Panel
            GameObject winPanel = CreateFullStretchPanel(canvasTransform, "LevelCompletePanel", new Color(0f, 0f, 0f, 0.78f));

            TextMeshProUGUI winTitle = CreateText(
                winPanel.transform, "WinTitle", "LEVEL COMPLETE!", 72, new Color(0.25f, 1f, 0.45f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 150f), new Vector2(800f, 100f), TextAlignmentOptions.Center
            );
            winTitle.gameObject.AddComponent<LocalizedText>().SetKey("LEVEL_COMPLETE");

            TextMeshProUGUI finalTimeText = CreateText(
                winPanel.transform, "FinalTimeText", "Time: 00:00.00", 44, Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 50f), new Vector2(600f, 70f), TextAlignmentOptions.Center
            );
            finalTimeText.gameObject.AddComponent<LocalizedText>().SetKey("FINAL_TIME");

            Button nextLevelBtn = CreateButton(winPanel.transform, "NextLevelBtn", "Next Level", new Color(0.15f, 0.8f, 0.35f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -45f), new Vector2(280f, 65f));
            AddLoc(nextLevelBtn, "NEXT_LEVEL");
            uiManager.SetNextLevelButton(nextLevelBtn);

            Button winRestartBtn = CreateButton(
                winPanel.transform, "WinRestartButton", "Play Again", new Color(0.2f, 0.55f, 0.9f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -130f), new Vector2(280f, 65f));
            AddLoc(winRestartBtn, "PLAY_AGAIN");

            Button winMenuBtn = CreateButton(
                winPanel.transform, "WinMenuButton", "Main Menu", new Color(0.25f, 0.28f, 0.35f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -215f), new Vector2(280f, 65f));
            AddLoc(winMenuBtn, "MAIN_MENU");
            winPanel.SetActive(false);

            // 4. Game Over Panel
            GameObject gameOverPanel = CreateFullStretchPanel(canvasTransform, "GameOverPanel", new Color(0.12f, 0f, 0.02f, 0.82f));

            Button saveCoinsBtn = CreateButton(gameOverPanel.transform, "SaveStreakCoinsBtn", "Save Streak (100)",
                new Color(0.95f, 0.65f, 0.12f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(160f, -155f), new Vector2(290f, 65f));


            TextMeshProUGUI gameOverTitle = CreateText(
                gameOverPanel.transform, "GameOverTitle", "GAME OVER", 76, new Color(1f, 0.25f, 0.3f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 110f), new Vector2(700f, 100f), TextAlignmentOptions.Center
            );
            gameOverTitle.gameObject.AddComponent<LocalizedText>().SetKey("GAME_OVER");

            Button retryBtn = CreateButton(
                gameOverPanel.transform, "RetryButton", "Retry",
                new Color(0.85f, 0.2f, 0.25f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -20f), new Vector2(260f, 75f)
            );
            AddLoc(retryBtn, "RETRY");

            Button gameOverMenuBtn = CreateButton(
                gameOverPanel.transform, "GameOverMenuButton", "Main Menu",
                new Color(0.22f, 0.25f, 0.32f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -115f), new Vector2(260f, 65f)
            );
            AddLoc(gameOverMenuBtn, "MAIN_MENU");

            gameOverPanel.SetActive(false);

            // 5. Restart Confirm Panel
            GameObject restartConfirmPanel = CreateFullStretchPanel(canvasTransform, "RestartConfirmPanel", new Color(0f, 0f, 0f, 0.75f));

            GameObject confirmBox = new GameObject("Box", typeof(RectTransform), typeof(Image));
            confirmBox.transform.SetParent(restartConfirmPanel.transform, false);
            var boxRect = confirmBox.GetComponent<RectTransform>();
            boxRect.anchorMin = boxRect.anchorMax = boxRect.pivot = new Vector2(0.5f, 0.5f);
            boxRect.sizeDelta = new Vector2(620f, 340f);
            confirmBox.GetComponent<Image>().color = new Color(0.11f, 0.14f, 0.22f, 0.98f);

            TextMeshProUGUI rcTitle = CreateText(confirmBox.transform, "Title", "RESTART LEVEL?", 42, new Color(1f, 0.75f, 0.2f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -30f), new Vector2(560f, 60f), TextAlignmentOptions.Center);
            rcTitle.gameObject.AddComponent<LocalizedText>().SetKey("RESTART_TITLE");

            TextMeshProUGUI rcWarn = CreateText(confirmBox.transform, "WarnText", "Your Winstreak will be reset!", 30, Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 15f), new Vector2(560f, 110f), TextAlignmentOptions.Center);
            rcWarn.gameObject.AddComponent<LocalizedText>().SetKey("RESTART_WARN");

            Button rcYesBtn = CreateButton(confirmBox.transform, "YesBtn", "Yes", new Color(0.85f, 0.22f, 0.25f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-130f, 35f), new Vector2(220f, 70f));
            AddLoc(rcYesBtn, "YES");

            Button rcNoBtn = CreateButton(confirmBox.transform, "NoBtn", "Cancel", new Color(0.25f, 0.3f, 0.4f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(130f, 35f), new Vector2(220f, 70f));
            AddLoc(rcNoBtn, "NO");

            restartConfirmPanel.SetActive(false);
            uiManager.SetRestartConfirmUI(restartConfirmPanel, rcYesBtn, rcNoBtn);

            // 6. Pause Panel
            GameObject pausePanel = CreateFullStretchPanel(canvasTransform, "PausePanel", new Color(0f, 0f, 0f, 0.72f));

            GameObject pauseBox = new GameObject("Box", typeof(RectTransform), typeof(Image));
            pauseBox.transform.SetParent(pausePanel.transform, false);
            var pRect = pauseBox.GetComponent<RectTransform>();
            pRect.anchorMin = pRect.anchorMax = pRect.pivot = new Vector2(0.5f, 0.5f);
            pRect.sizeDelta = new Vector2(460f, 420f);
            pauseBox.GetComponent<Image>().color = new Color(0.11f, 0.14f, 0.22f, 0.98f);

            TextMeshProUGUI pauseTitle = CreateText(pauseBox.transform, "Title", "PAUSE", 48, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -30f), new Vector2(400f, 65f), TextAlignmentOptions.Center);
            pauseTitle.gameObject.AddComponent<LocalizedText>().SetKey("PAUSE");

            Button resumeBtn = CreateButton(pauseBox.transform, "ResumeBtn", "Resume", new Color(0.15f, 0.8f, 0.35f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 45f), new Vector2(300f, 70f));
            AddLoc(resumeBtn, "RESUME");

            Button pauseRestartBtn = CreateButton(pauseBox.transform, "PauseRestartBtn", "Restart", new Color(0.2f, 0.55f, 0.9f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -45f), new Vector2(300f, 70f));
            AddLoc(pauseRestartBtn, "RESTART");

            Button pauseMenuBtn = CreateButton(pauseBox.transform, "PauseMenuBtn", "Main Menu", new Color(0.25f, 0.28f, 0.35f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -135f), new Vector2(300f, 70f));
            AddLoc(pauseMenuBtn, "MAIN_MENU");

            pausePanel.SetActive(false);
            uiManager.SetPauseUI(hudPauseBtn, pausePanel, resumeBtn, pauseRestartBtn, pauseMenuBtn);

            // 7. Save Streak Popup (5 секунд перед Game Over)
            GameObject savePanel = CreateFullStretchPanel(canvasTransform, "SaveStreakPanel", new Color(0f, 0f, 0f, 0.78f));

            GameObject saveBox = new GameObject("Box", typeof(RectTransform), typeof(Image));
            saveBox.transform.SetParent(savePanel.transform, false);
            var sRect = saveBox.GetComponent<RectTransform>();
            sRect.anchorMin = sRect.anchorMax = sRect.pivot = new Vector2(0.5f, 0.5f);
            sRect.sizeDelta = new Vector2(560f, 430f);
            saveBox.GetComponent<Image>().color = new Color(0.11f, 0.14f, 0.22f, 0.98f);

            TextMeshProUGUI saveTitle = CreateText(saveBox.transform, "Title", "SAVE STREAK?", 44, new Color(1f, 0.85f, 0.2f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -25f), new Vector2(500f, 60f), TextAlignmentOptions.Center);
            saveTitle.gameObject.AddComponent<LocalizedText>().SetKey("SAVE_STREAK_TITLE");

            TextMeshProUGUI saveTimerTxt = CreateText(saveBox.transform, "TimerText", "5", 64, Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 65f), new Vector2(150f, 80f), TextAlignmentOptions.Center);

            Button saveAdBtn = CreateButton(saveBox.transform, "SaveStreakAdBtn", "Save Streak (Ad)",
                new Color(0.18f, 0.78f, 0.38f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -25f), new Vector2(420f, 65f));
            AddLoc(saveAdBtn, "SAVE_STREAK_AD");

            Button saveStreakCoinsBtn = CreateButton(saveBox.transform, "SaveStreakCoinsBtn", "Save Streak (100)",
                new Color(0.95f, 0.65f, 0.12f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -105f), new Vector2(420f, 65f));

            Button saveSkipBtn = CreateButton(saveBox.transform, "SaveStreakSkipBtn", "No, thanks",
                new Color(0.25f, 0.28f, 0.35f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 20f), new Vector2(240f, 50f));
            AddLoc(saveSkipBtn, "SKIP");

            savePanel.SetActive(false);


            // Привязка ссылок к UIManager
            uiManager.SetHudPanel(hudPanel);
            uiManager.SetTimerText(timerText);
            uiManager.SetLevelCompletePanel(winPanel);
            uiManager.SetFinalTimeText(finalTimeText);
            uiManager.SetWinRestartButton(winRestartBtn);
            uiManager.SetWinMenuButton(winMenuBtn);
            uiManager.SetGameOverPanel(gameOverPanel);
            uiManager.SetRetryButton(retryBtn);
            uiManager.SetGameOverMenuButton(gameOverMenuBtn);
            uiManager.SetStreakText(streakText);
            uiManager.SetCoinsText(coinsText);
            uiManager.SetLevelProgressUI(fillImg, lvlProgText);
            uiManager.SetSaveStreakUI(savePanel, saveTimerTxt, saveAdBtn, saveCoinsBtn, saveSkipBtn);
            uiManager.SetBoosterUI(
                shdBtn, shdBtn.GetComponentInChildren<TextMeshProUGUI>(),
                tngBtn, tngBtn.GetComponentInChildren<TextMeshProUGUI>(),
                grvBtn, grvBtn.GetComponentInChildren<TextMeshProUGUI>()
            );

            EditorUtility.SetDirty(uiManager);
        }

        private static void AddLoc(Component target, string key)
        {
            var tmp = target.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null) tmp.gameObject.AddComponent<LocalizedText>().SetKey(key);
        }

        private static void AddLoc(GameObject target, string key)
        {
            var tmp = target.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null) tmp.gameObject.AddComponent<LocalizedText>().SetKey(key);
        }

        private static void ClearExisting(Transform parent, string name)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }
        }

        private static GameObject CreateFullStretchPanel(Transform parent, string name, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform));
            panel.transform.SetParent(parent, false);

            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            if (color.a > 0f)
            {
                Image img = panel.AddComponent<Image>();
                img.color = color;
            }

            return panel;
        }

        private static TextMeshProUGUI CreateText(
            Transform parent, string name, string content, float fontSize, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size,
            TextAlignmentOptions alignment)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);

            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;

            TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.fontStyle = FontStyles.Bold;

            return tmp;
        }

        private static Button CreateButton(
            Transform parent, string name, string label, Color bgColor,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            GameObject btnObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            btnObj.transform.SetParent(parent, false);

            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;

            Image img = btnObj.GetComponent<Image>();
            img.color = bgColor;

            Button btn = btnObj.GetComponent<Button>();
            btn.targetGraphic = img;

            CreateText(
                btnObj.transform, "Text", label, 32, Color.white,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero, TextAlignmentOptions.Center
            );

            return btn;
        }

        private static GameObject CreateHoldButton(
            Transform parent, string name, string label, MobileAction action, Color bgColor,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            GameObject btnObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(HoldButton));
            btnObj.transform.SetParent(parent, false);

            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;

            btnObj.GetComponent<Image>().color = bgColor;
            btnObj.GetComponent<HoldButton>().SetAction(action);

            CreateText(
                btnObj.transform, "Text", label, 44, Color.white,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero, TextAlignmentOptions.Center
            );

            return btnObj;
        }
    }
}
