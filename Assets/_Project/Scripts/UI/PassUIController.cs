using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlimeSwing.Core;

namespace SlimeSwing.UI
{
    public class PassUIController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private Button[] tierButtons;

        private void OnEnable()
        {
            RefreshPass();
            if (SlimePassManager.Instance != null)
                SlimePassManager.Instance.OnPassUpdated += RefreshPass;
            LocalizationManager.OnLanguageChanged += RefreshPass;
        }

        private void OnDisable()
        {
            if (SlimePassManager.Instance != null)
                SlimePassManager.Instance.OnPassUpdated -= RefreshPass;
            LocalizationManager.OnLanguageChanged -= RefreshPass;
        }

        private void Start()
        {
            if (tierButtons != null)
            {
                for (int i = 0; i < tierButtons.Length; i++)
                {
                    int idx = i;
                    if (tierButtons[i] != null)
                        tierButtons[i].onClick.AddListener(() => SlimePassManager.Instance?.ClaimReward(idx));
                }
            }
            RefreshPass();
        }

        public void RefreshPass()
        {
            var pm = SlimePassManager.Instance;
            if (pm == null) return;

            if (progressText != null)
                progressText.text = $"{LocalizationManager.Get("SLIME_PASS")} — {LocalizationManager.Get("TOTAL_WINS")}: {pm.TotalWins}";

            if (tierButtons == null) return;
            for (int i = 0; i < tierButtons.Length && i < pm.TierWinsRequired.Length; i++)
            {
                var btn = tierButtons[i];
                if (btn == null) continue;

                bool claimed = pm.IsClaimed(i);
                bool canClaim = pm.CanClaim(i);

                string status = claimed
                    ? LocalizationManager.Get("CLAIMED")
                    : (canClaim
                        ? LocalizationManager.Get("CLAIM")
                        : $"{LocalizationManager.Get("NEED")} {pm.TierWinsRequired[i]} {LocalizationManager.Get("WINS")}");

                var tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null) tmp.text = $"{LocalizationManager.Get("TIER")} {i + 1}\n{LocalizationManager.Get($"PASS_REWARD_{i}")}\n[{status}]";

                var img = btn.GetComponent<Image>();
                if (img != null)
                {
                    if (claimed) img.color = new Color(0.22f, 0.25f, 0.3f);
                    else if (canClaim) img.color = new Color(0.18f, 0.78f, 0.35f);
                    else img.color = new Color(0.35f, 0.2f, 0.55f);
                }
            }
        }


        public void Setup(TextMeshProUGUI progress, Button[] buttons)
        {
            progressText = progress;
            tierButtons = buttons;
        }
    }
}
