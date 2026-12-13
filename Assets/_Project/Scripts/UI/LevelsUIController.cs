using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlimeSwing.Core;

namespace SlimeSwing.UI
{
    public class LevelsUIController : MonoBehaviour
    {
        [SerializeField] private Button[] levelButtons;
        [SerializeField] private Button mainPlayButton;

        private void OnEnable()
        {
            RefreshLevels();
            if (SlimePassManager.Instance != null)
                SlimePassManager.Instance.OnPassUpdated += RefreshLevels;
            LocalizationManager.OnLanguageChanged += RefreshLevels;
        }

        private void OnDisable()
        {
            if (SlimePassManager.Instance != null)
                SlimePassManager.Instance.OnPassUpdated -= RefreshLevels;
            LocalizationManager.OnLanguageChanged -= RefreshLevels;
        }

        private void Start()
        {
            if (levelButtons != null)
            {
                for (int i = 0; i < levelButtons.Length; i++)
                {
                    int levelNum = i + 1;
                    if (levelButtons[i] != null)
                        levelButtons[i].onClick.AddListener(() => OnLevelClicked(levelNum));
                }
            }
            RefreshLevels();
        }

        private void OnLevelClicked(int levelNum)
        {
            var pm = SlimePassManager.Instance;
            if (pm == null || levelNum > pm.UnlockedLevel) return;

            pm.SelectLevel(levelNum);
            if (mainPlayButton != null) mainPlayButton.onClick.Invoke();
        }

        public void RefreshLevels()
        {
            int unlocked = SlimePassManager.Instance != null ? SlimePassManager.Instance.UnlockedLevel : 1;
            int selected = SlimePassManager.Instance != null ? SlimePassManager.Instance.SelectedLevel : 1;

            if (levelButtons == null) return;
            for (int i = 0; i < levelButtons.Length; i++)
            {
                int lvl = i + 1;
                var btn = levelButtons[i];
                if (btn == null) continue;

                bool isUnlocked = lvl <= unlocked;
                string lvlWord = LocalizationManager.Get("LEVEL");
                string stateWord = isUnlocked
                    ? (lvl == selected ? LocalizationManager.Get("PLAY") : LocalizationManager.Get("OPEN"))
                    : LocalizationManager.Get("LOCKED");

                var tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null) tmp.text = $"{lvlWord} {lvl}\n{stateWord}";

                var img = btn.GetComponent<Image>();
                if (img != null)
                {
                    if (!isUnlocked) img.color = new Color(0.2f, 0.22f, 0.28f);
                    else if (lvl == selected) img.color = new Color(0.15f, 0.78f, 0.35f);
                    else img.color = new Color(0.2f, 0.5f, 0.85f);
                }
            }
        }


        public void Setup(Button[] buttons, Button playBtn)
        {
            levelButtons = buttons;
            mainPlayButton = playBtn;
        }
    }
}
