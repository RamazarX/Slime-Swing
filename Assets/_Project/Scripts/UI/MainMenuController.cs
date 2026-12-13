using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlimeSwing.Core;

namespace SlimeSwing.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("Top Bar")]
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private TextMeshProUGUI levelCardText;
        [SerializeField] private Button profileBtn;
        [SerializeField] private Button settingsBtn;
        [SerializeField] private Button addCoinsBtn;

        [Header("Center Tabs")]
        [SerializeField] private GameObject homeTab;
        [SerializeField] private GameObject shopTab;
        [SerializeField] private GameObject levelsTab;
        [SerializeField] private GameObject passTab;

        [Header("Bottom Navigation")]
        [SerializeField] private Button navShopBtn;
        [SerializeField] private Button navHomeBtn;
        [SerializeField] private Button navLevelsBtn;
        [SerializeField] private Button navPassBtn;

        [Header("Popups")]
        [SerializeField] private GameObject settingsPopup;
        [SerializeField] private Button closeSettingsBtn;
        [SerializeField] private Button soundToggleBtn;
        [SerializeField] private Button vibroToggleBtn;
        [SerializeField] private Button musicToggleBtn;
        [SerializeField] private Button resetProgressBtn;
        [SerializeField] private Button langToggleBtn;
        [SerializeField] private GameObject profilePopup;
        [SerializeField] private Button closeProfileBtn;
        [SerializeField] private TextMeshProUGUI profileStatsText;

        private void OnEnable()
        {
            RefreshUI();
            if (WinstreakManager.Instance != null)
                WinstreakManager.Instance.OnMetaUpdated += RefreshUI;
            if (SlimePassManager.Instance != null)
                SlimePassManager.Instance.OnPassUpdated += RefreshUI;
            LocalizationManager.OnLanguageChanged += RefreshUI;
        }

        private void OnDisable()
        {
            if (WinstreakManager.Instance != null)
                WinstreakManager.Instance.OnMetaUpdated -= RefreshUI;
            if (SlimePassManager.Instance != null)
                SlimePassManager.Instance.OnPassUpdated -= RefreshUI;
            LocalizationManager.OnLanguageChanged -= RefreshUI;

        }

        private void Start()
        {
            if (profileBtn) profileBtn.onClick.AddListener(() => TogglePopup(profilePopup, true));
            if (settingsBtn) settingsBtn.onClick.AddListener(() => TogglePopup(settingsPopup, true));
            if (addCoinsBtn) addCoinsBtn.onClick.AddListener(() => SwitchTab(shopTab));

            if (navShopBtn) navShopBtn.onClick.AddListener(() => SwitchTab(shopTab));
            if (navHomeBtn) navHomeBtn.onClick.AddListener(() => SwitchTab(homeTab));
            if (navLevelsBtn) navLevelsBtn.onClick.AddListener(() => SwitchTab(levelsTab));
            if (navPassBtn) navPassBtn.onClick.AddListener(() => SwitchTab(passTab));

            if (closeSettingsBtn) closeSettingsBtn.onClick.AddListener(() => TogglePopup(settingsPopup, false));
            if (closeProfileBtn) closeProfileBtn.onClick.AddListener(() => TogglePopup(profilePopup, false));

            if (langToggleBtn) langToggleBtn.onClick.AddListener(LocalizationManager.ToggleLanguage);
            if (soundToggleBtn) soundToggleBtn.onClick.AddListener(() => { SettingsManager.SoundOn = !SettingsManager.SoundOn; UpdateSettingsVisuals(); });
            if (vibroToggleBtn) vibroToggleBtn.onClick.AddListener(() => { SettingsManager.VibrationOn = !SettingsManager.VibrationOn; UpdateSettingsVisuals(); });
            if (musicToggleBtn) musicToggleBtn.onClick.AddListener(() => { SettingsManager.MusicOn = !SettingsManager.MusicOn; UpdateSettingsVisuals(); });
            if (resetProgressBtn) resetProgressBtn.onClick.AddListener(OnResetProgress);

            SwitchTab(homeTab);
            RefreshUI();
        }

        public void SwitchTab(GameObject activeTab)
        {
            if (homeTab) homeTab.SetActive(activeTab == homeTab);
            if (shopTab) shopTab.SetActive(activeTab == shopTab);
            if (levelsTab) levelsTab.SetActive(activeTab == levelsTab);
            if (passTab) passTab.SetActive(activeTab == passTab);
            if (settingsPopup) settingsPopup.SetActive(false);
            if (profilePopup) profilePopup.SetActive(false);
        }

        private void TogglePopup(GameObject popup, bool show)
        {
            if (settingsPopup) settingsPopup.SetActive(false);
            if (profilePopup) profilePopup.SetActive(false);
            if (popup) popup.SetActive(show);
            RefreshUI();
        }

        public void RefreshUI()
        {
            int coins = WinstreakManager.Instance != null ? WinstreakManager.Instance.Coins : 0;
            int streak = WinstreakManager.Instance != null ? WinstreakManager.Instance.CurrentStreak : 0;
            int best = WinstreakManager.Instance != null ? WinstreakManager.Instance.BestStreak : 0;

            if (coinsText) coinsText.text = coins.ToString();
            if (profileStatsText)
            {
                profileStatsText.text =
                    $"{LocalizationManager.Get("PROF_PLAYER")}: {SettingsManager.Nickname}\n\n" +
                    $"{LocalizationManager.Get("PROF_CURR_STREAK")}: {streak}\n" +
                    $"{LocalizationManager.Get("PROF_MAX_STREAK")}: {best}\n" +
                    $"{LocalizationManager.Get("PROF_TOTAL_COINS")}: {coins}";
            }

            if (levelCardText != null)
            {
                int lvl = SlimePassManager.Instance != null ? SlimePassManager.Instance.SelectedLevel : 1;
                levelCardText.text = $"{LocalizationManager.Get("LEVEL")} {lvl}\nLAB ESCAPE";
            }

            UpdateSettingsVisuals();
        }

        private void UpdateSettingsVisuals()
        {
            SetToggleColor(soundToggleBtn, SettingsManager.SoundOn, LocalizationManager.Get("SOUND"));
            SetToggleColor(vibroToggleBtn, SettingsManager.VibrationOn, LocalizationManager.Get("VIBRO"));
            SetToggleColor(musicToggleBtn, SettingsManager.MusicOn, LocalizationManager.Get("MUSIC"));

            if (langToggleBtn != null)
            {
                var txt = langToggleBtn.GetComponentInChildren<TextMeshProUGUI>();
                if (txt) txt.text = LocalizationManager.Get("LANG");
            }
        }

        private void SetToggleColor(Button btn, bool state, string label)
        {
            if (btn == null) return;
            var img = btn.GetComponent<Image>();
            if (img) img.color = state ? new Color(0.18f, 0.78f, 0.35f) : new Color(0.35f, 0.35f, 0.4f);
            var txt = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (txt) txt.text = $"{label}\n{LocalizationManager.Get(state ? "ON" : "OFF")}";
        }


        private void OnResetProgress()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            RefreshUI();
            Debug.Log("[MainMenu] Progress reset!");
        }

        // Сеттеры для генератора сцены
        public void SetTopBar(TextMeshProUGUI coins, Button profile, Button settings, Button addCoins)
        {
            coinsText = coins; profileBtn = profile; settingsBtn = settings; addCoinsBtn = addCoins;
        }
        public void SetTabs(GameObject home, GameObject shop, GameObject levels, GameObject pass)
        {
            homeTab = home; shopTab = shop; levelsTab = levels; passTab = pass;
        }
        public void SetNavButtons(Button shop, Button home, Button levels, Button pass)
        {
            navShopBtn = shop; navHomeBtn = home; navLevelsBtn = levels; navPassBtn = pass;
        }
        public void SetSettingsPopup(GameObject popup, Button close, Button sound, Button vibro, Button music, Button lang, Button reset)
        {
            settingsPopup = popup; closeSettingsBtn = close;
            soundToggleBtn = sound; vibroToggleBtn = vibro; musicToggleBtn = music;
            langToggleBtn = lang; resetProgressBtn = reset;
        }

        public void SetProfilePopup(GameObject popup, Button close, TextMeshProUGUI stats)
        {
            profilePopup = popup; closeProfileBtn = close; profileStatsText = stats;
        }
        public void SetLevelCardText(TextMeshProUGUI txt) => levelCardText = txt;

    }
}
