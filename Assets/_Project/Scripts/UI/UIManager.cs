using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlimeSwing.Core;

namespace SlimeSwing.UI
{
    public class UIManager : MonoBehaviour
    {
        private static bool hasStartedOnce = false;

        [Header("Main Menu Panel")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton;

        [Header("HUD Panels")]
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI streakText;
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private Button hudPauseButton;

        [Header("Booster HUD Buttons")]
        [SerializeField] private Button shieldBoosterBtn;
        [SerializeField] private TextMeshProUGUI shieldCountText;
        [SerializeField] private Button tongueBoosterBtn;
        [SerializeField] private TextMeshProUGUI tongueCountText;
        [SerializeField] private Button gravityBoosterBtn;
        [SerializeField] private TextMeshProUGUI gravityCountText;

        [Header("Pause & Restart Confirm")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button pauseResumeBtn;
        [SerializeField] private Button pauseRestartBtn;
        [SerializeField] private Button pauseMenuBtn;
        [SerializeField] private GameObject restartConfirmPanel;
        [SerializeField] private Button restartYesBtn;
        [SerializeField] private Button restartNoBtn;

        [Header("Level Complete Panel")]
        [SerializeField] private GameObject levelCompletePanel;
        [SerializeField] private TextMeshProUGUI finalTimeText;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button winRestartButton;
        [SerializeField] private Button winMenuButton;

        [Header("Game Over Panel")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button gameOverMenuButton;

        [Header("Level Progress")]
        [SerializeField] private Image levelProgressFill;
        [SerializeField] private TextMeshProUGUI levelProgressText;

        [Header("Save Streak Popup")]
        [SerializeField] private GameObject saveStreakPanel;
        [SerializeField] private TextMeshProUGUI saveStreakTimerText;
        [SerializeField] private Button saveStreakAdBtn;
        [SerializeField] private Button saveStreakCoinsBtn;
        [SerializeField] private Button saveStreakSkipBtn;

        private float saveStreakCountdown = 0f;
        private bool isSaveStreakTimerActive = false;

        public void SetSaveStreakUI(GameObject panel, TextMeshProUGUI timerTxt, Button adBtn, Button coinsBtn, Button skipBtn)
        {
            saveStreakPanel = panel;
            saveStreakTimerText = timerTxt;
            saveStreakAdBtn = adBtn;
            saveStreakCoinsBtn = coinsBtn;
            saveStreakSkipBtn = skipBtn;
        }


        public void SetSaveStreakUI(Button adBtn, Button coinsBtn)
        {
            saveStreakAdBtn = adBtn;
            saveStreakCoinsBtn = coinsBtn;
        }

        private Transform playerTransform;

        private void Start()
        {
            if (saveStreakAdBtn != null) saveStreakAdBtn.onClick.AddListener(OnSaveStreakAdClicked);
            if (saveStreakCoinsBtn != null) saveStreakCoinsBtn.onClick.AddListener(OnSaveStreakCoinsClicked);
            if (saveStreakSkipBtn != null) saveStreakSkipBtn.onClick.AddListener(ShowActualGameOver);


            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += HandleStateChanged;
                GameManager.Instance.OnTimerUpdated += HandleTimerUpdated;
            }

            if (WinstreakManager.Instance != null)
            {
                WinstreakManager.Instance.OnMetaUpdated += UpdateMetaUI;
                UpdateMetaUI();
            }

            if (BoosterManager.Instance != null)
            {
                BoosterManager.Instance.OnBoostersChanged += UpdateBoosterUI;
                UpdateBoosterUI();
            }

            // Бустеры
            if (shieldBoosterBtn != null) shieldBoosterBtn.onClick.AddListener(() => BoosterManager.Instance?.UseShield());
            if (tongueBoosterBtn != null) tongueBoosterBtn.onClick.AddListener(() => BoosterManager.Instance?.UseLongTongue());
            if (gravityBoosterBtn != null) gravityBoosterBtn.onClick.AddListener(() => BoosterManager.Instance?.UseLowGravity());

            // Меню, победа и поражение
            if (playButton != null) playButton.onClick.AddListener(OnPlayClicked);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuitClicked);
            if (nextLevelButton != null) nextLevelButton.onClick.AddListener(OnNextLevelClicked);
            if (winRestartButton != null) winRestartButton.onClick.AddListener(OnRestartClicked);
            if (retryButton != null) retryButton.onClick.AddListener(OnRestartClicked);
            if (winMenuButton != null) winMenuButton.onClick.AddListener(OnMenuClicked);
            if (gameOverMenuButton != null) gameOverMenuButton.onClick.AddListener(OnMenuClicked);

            // Пауза и подтверждение рестарта
            if (hudPauseButton != null) hudPauseButton.onClick.AddListener(OnPauseClicked);
            if (pauseResumeBtn != null) pauseResumeBtn.onClick.AddListener(OnResumeClicked);
            if (pauseRestartBtn != null) pauseRestartBtn.onClick.AddListener(OnPauseRestartClicked);
            if (pauseMenuBtn != null) pauseMenuBtn.onClick.AddListener(OnMenuClicked);
            if (restartYesBtn != null) restartYesBtn.onClick.AddListener(OnRestartConfirmed);
            if (restartNoBtn != null) restartNoBtn.onClick.AddListener(OnRestartCancelled);

            if (!hasStartedOnce && mainMenuPanel != null)
            {
                ShowMainMenuUI();
            }
            else
            {
                Time.timeScale = 1f;
                ShowPlayingUI();
            }
        }
        public void SetLevelProgressUI(Image fillImg, TextMeshProUGUI lvlText)
        {
            levelProgressFill = fillImg;
            levelProgressText = lvlText;
        }

        private void Update()
        {
            if (levelProgressFill == null || LevelManager.Instance == null) return;

            if (playerTransform == null)
            {
                var p = FindFirstObjectByType<SlimeSwing.Player.ChameleonController>();
                if (p != null) playerTransform = p.transform;
                else return;
            }
            if (isSaveStreakTimerActive)
            {
                saveStreakCountdown -= Time.unscaledDeltaTime;
                if (saveStreakTimerText != null)
                    saveStreakTimerText.text = Mathf.CeilToInt(Mathf.Max(0f, saveStreakCountdown)).ToString();

                if (saveStreakCountdown <= 0f)
                    ShowActualGameOver();
            }


            float startX = LevelManager.Instance.CurrentStartX;
            float exitX = LevelManager.Instance.CurrentExitX;
            float progress = Mathf.InverseLerp(startX, exitX, playerTransform.position.x);
            levelProgressFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(progress), 1f);


            if (levelProgressText != null)
                levelProgressText.text = $"{LevelManager.Instance.CurrentLevelNumber}/{LevelManager.Instance.TotalLevels}";
        }
        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
                GameManager.Instance.OnTimerUpdated -= HandleTimerUpdated;
            }
            if (WinstreakManager.Instance != null) WinstreakManager.Instance.OnMetaUpdated -= UpdateMetaUI;
            if (BoosterManager.Instance != null) BoosterManager.Instance.OnBoostersChanged -= UpdateBoosterUI;
        }

        // === UI UPDATES ===

        private void UpdateMetaUI()
        {
            if (WinstreakManager.Instance == null) return;

            if (streakText != null)
            {
                int streak = WinstreakManager.Instance.CurrentStreak;
                streakText.text = streak <= 0
                    ? $"{LocalizationManager.Get("HUD_STREAK")}: 0 ({LocalizationManager.Get("HUD_WIN_STREAK")})"
                    : $"{LocalizationManager.Get("HUD_STREAK")}: {streak}";
            }

            if (coinsText != null)
                coinsText.text = $"{LocalizationManager.Get("HUD_COINS")}: {WinstreakManager.Instance.Coins}";
        }

        private void UpdateBoosterUI()
        {
            if (BoosterManager.Instance == null) return;
            if (shieldCountText != null) shieldCountText.text = $"{LocalizationManager.Get("SHD_SHORT")} {BoosterManager.Instance.ShieldCount}";
            if (tongueCountText != null) tongueCountText.text = $"{LocalizationManager.Get("TNG_SHORT")} {BoosterManager.Instance.LongTongueCount}";
            if (gravityCountText != null) gravityCountText.text = $"{LocalizationManager.Get("GRV_SHORT")} {BoosterManager.Instance.LowGravityCount}";
        }

        private void HandleStateChanged(GameManager.GameState newState)
        {
            switch (newState)
            {
                case GameManager.GameState.Playing:
                    if (hasStartedOnce) ShowPlayingUI();
                    break;
                case GameManager.GameState.Won:
                    ShowWinUI();
                    break;
                case GameManager.GameState.GameOver:
                    ShowGameOverUI();
                    break;
            }
        }

        private void HandleTimerUpdated(float time)
        {
            if (timerText != null)
                timerText.text = FormatTime(time);
        }

        private string FormatTime(float time)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            int milliseconds = Mathf.FloorToInt((time * 100f) % 100f);
            return $"{minutes:00}:{seconds:00}.{milliseconds:00}";
        }

        // === PANEL STATES ===

        private void HideAllPanels()
        {
            if (mainMenuPanel) mainMenuPanel.SetActive(false);
            if (hudPanel) hudPanel.SetActive(false);
            if (levelCompletePanel) levelCompletePanel.SetActive(false);
            if (gameOverPanel) gameOverPanel.SetActive(false);
            if (pausePanel) pausePanel.SetActive(false);
            if (restartConfirmPanel) restartConfirmPanel.SetActive(false);
            if (saveStreakPanel) saveStreakPanel.SetActive(false);
            isSaveStreakTimerActive = false;
        }

        private void ShowMainMenuUI()
        {
            Time.timeScale = 0f;
            HideAllPanels();
            if (mainMenuPanel) mainMenuPanel.SetActive(true);
        }

        private void ShowPlayingUI()
        {
            HideAllPanels();
            if (hudPanel) hudPanel.SetActive(true);
        }

        private void ShowWinUI()
        {
            HideAllPanels();
            if (levelCompletePanel) levelCompletePanel.SetActive(true);

            if (finalTimeText != null && GameManager.Instance != null)
                finalTimeText.text = $"Time: {FormatTime(GameManager.Instance.LevelTimer)}";
        }

        private void ShowGameOverUI()
        {
            HideAllPanels();

            bool canSave = WinstreakManager.Instance != null && WinstreakManager.Instance.CanSaveStreak;
            if (canSave && saveStreakPanel != null)
            {
                saveStreakPanel.SetActive(true);
                saveStreakCountdown = 5f;
                isSaveStreakTimerActive = true;

                if (saveStreakCoinsBtn != null)
                {
                    int cost = WinstreakManager.Instance.SaveStreakCost;
                    var txt = saveStreakCoinsBtn.GetComponentInChildren<TextMeshProUGUI>();
                    if (txt != null) txt.text = $"{LocalizationManager.Get("SAVE_STREAK_COINS")} ({cost})";
                    saveStreakCoinsBtn.interactable = WinstreakManager.Instance.Coins >= cost;
                }
            }
            else
            {
                ShowActualGameOver();
            }
        }

        private void ShowActualGameOver()
        {
            isSaveStreakTimerActive = false;
            if (saveStreakPanel != null) saveStreakPanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
        }

        private void OnSaveStreakAdClicked()
        {
            WinstreakManager.Instance?.SaveStreakWithAd();
            OnRestartClicked();
        }

        private void OnSaveStreakCoinsClicked()
        {
            if (WinstreakManager.Instance != null && WinstreakManager.Instance.TrySaveStreakWithCoins())
            {
                OnRestartClicked();
            }
        }


        // === BUTTON HANDLERS ===

        private void OnPlayClicked()
        {
            hasStartedOnce = true;
            Time.timeScale = 1f;
            ShowPlayingUI();
        }

        private void OnRestartClicked()
        {
            hasStartedOnce = true;
            Time.timeScale = 1f;
            GameManager.Instance?.RestartLevel();
        }

        private void OnNextLevelClicked()
        {
            hasStartedOnce = true;
            Time.timeScale = 1f;

            if (SlimePassManager.Instance != null)
            {
                int next = Mathf.Min(SlimePassManager.Instance.SelectedLevel + 1, 6);
                SlimePassManager.Instance.SelectLevel(next);
            }
            GameManager.Instance?.RestartLevel();
        }

        private void OnMenuClicked()
        {
            hasStartedOnce = false;
            Time.timeScale = 1f;
            GameManager.Instance?.RestartLevel();
        }

        private void OnPauseClicked()
        {
            Time.timeScale = 0f;
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        private void OnResumeClicked()
        {
            Time.timeScale = 1f;
            if (pausePanel != null) pausePanel.SetActive(false);
            if (restartConfirmPanel != null) restartConfirmPanel.SetActive(false);
        }

        private void OnPauseRestartClicked()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
            if (restartConfirmPanel != null)
                restartConfirmPanel.SetActive(true);
            else
                OnRestartConfirmed();
        }

        private void OnRestartConfirmed()
        {
            hasStartedOnce = true;
            Time.timeScale = 1f;
            if (restartConfirmPanel != null) restartConfirmPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            WinstreakManager.Instance?.OnLose();
            GameManager.Instance?.RestartLevel();
        }

        private void OnRestartCancelled()
        {
            if (restartConfirmPanel != null) restartConfirmPanel.SetActive(false);
            if (pausePanel != null)
                pausePanel.SetActive(true);
            else
                Time.timeScale = 1f;
        }

        private void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // === SETUP SETTERS ===

        public void SetMainMenuPanel(GameObject panel) => mainMenuPanel = panel;
        public void SetPlayButton(Button btn) => playButton = btn;
        public void SetQuitButton(Button btn) => quitButton = btn;
        public void SetHudPanel(GameObject panel) => hudPanel = panel;
        public void SetTimerText(TextMeshProUGUI text) => timerText = text;
        public void SetStreakText(TextMeshProUGUI text) => streakText = text;
        public void SetCoinsText(TextMeshProUGUI text) => coinsText = text;
        public void SetLevelCompletePanel(GameObject panel) => levelCompletePanel = panel;
        public void SetFinalTimeText(TextMeshProUGUI text) => finalTimeText = text;
        public void SetNextLevelButton(Button btn) => nextLevelButton = btn;
        public void SetWinRestartButton(Button btn) => winRestartButton = btn;
        public void SetWinMenuButton(Button btn) => winMenuButton = btn;
        public void SetGameOverPanel(GameObject panel) => gameOverPanel = panel;
        public void SetRetryButton(Button btn) => retryButton = btn;
        public void SetGameOverMenuButton(Button btn) => gameOverMenuButton = btn;

        public void SetBoosterUI(Button shdBtn, TextMeshProUGUI shdTxt, Button tngBtn, TextMeshProUGUI tngTxt, Button grvBtn, TextMeshProUGUI grvTxt)
        {
            shieldBoosterBtn = shdBtn; shieldCountText = shdTxt;
            tongueBoosterBtn = tngBtn; tongueCountText = tngTxt;
            gravityBoosterBtn = grvBtn; gravityCountText = grvTxt;
        }

        public void SetPauseUI(Button pauseBtn, GameObject panel, Button resumeBtn, Button restartBtn, Button menuBtn)
        {
            hudPauseButton = pauseBtn;
            pausePanel = panel;
            pauseResumeBtn = resumeBtn;
            pauseRestartBtn = restartBtn;
            pauseMenuBtn = menuBtn;
        }

        public void SetRestartConfirmUI(GameObject panel, Button yesBtn, Button noBtn)
        {
            restartConfirmPanel = panel;
            restartYesBtn = yesBtn;
            restartNoBtn = noBtn;
        }
    }
}