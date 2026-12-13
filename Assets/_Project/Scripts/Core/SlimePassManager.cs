using System;
using UnityEngine;

namespace SlimeSwing.Core
{
    public class SlimePassManager : MonoBehaviour
    {
        private const string KEY_TOTAL_WINS = "SlimeSwing_TotalWins";
        private const string KEY_UNLOCKED_LEVEL = "SlimeSwing_UnlockedLevel";
        private const string KEY_SELECTED_LEVEL = "SlimeSwing_SelectedLevel";
        private const string KEY_CLAIMED_PREFIX = "SlimeSwing_PassClaimed_";

        public static SlimePassManager Instance { get; private set; }

        public readonly int[] TierWinsRequired = { 1, 3, 5, 8 };
        public readonly string[] TierRewardLabels = { "200 COINS", "+2 SHIELDS", "+2 TNG & GRV", "1000 COINS" };

        public int TotalWins { get; private set; }
        public int UnlockedLevel { get; private set; }
        public int SelectedLevel { get; private set; }

        public event Action OnPassUpdated;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            TotalWins = PlayerPrefs.GetInt(KEY_TOTAL_WINS, 0);
            UnlockedLevel = PlayerPrefs.GetInt(KEY_UNLOCKED_LEVEL, 1);
            SelectedLevel = PlayerPrefs.GetInt(KEY_SELECTED_LEVEL, 1);
        }

        private void Start()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged += HandleStateChanged;
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
        }

        private void HandleStateChanged(GameManager.GameState newState)
        {
            if (newState == GameManager.GameState.Won)
            {
                TotalWins++;
                if (SelectedLevel >= UnlockedLevel && UnlockedLevel < 6)
                    UnlockedLevel++;

                PlayerPrefs.SetInt(KEY_TOTAL_WINS, TotalWins);
                PlayerPrefs.SetInt(KEY_UNLOCKED_LEVEL, UnlockedLevel);
                PlayerPrefs.Save();
                OnPassUpdated?.Invoke();
            }
        }

        public void SelectLevel(int level)
        {
            if (level < 1 || level > UnlockedLevel) return;
            SelectedLevel = level;
            PlayerPrefs.SetInt(KEY_SELECTED_LEVEL, SelectedLevel);
            PlayerPrefs.Save();
            OnPassUpdated?.Invoke();
        }

        public bool IsClaimed(int tierIndex) => PlayerPrefs.GetInt(KEY_CLAIMED_PREFIX + tierIndex, 0) == 1;

        public bool CanClaim(int tierIndex)
        {
            if (tierIndex < 0 || tierIndex >= TierWinsRequired.Length) return false;
            return !IsClaimed(tierIndex) && TotalWins >= TierWinsRequired[tierIndex];
        }

        public bool ClaimReward(int tierIndex)
        {
            if (!CanClaim(tierIndex)) return false;

            switch (tierIndex)
            {
                case 0: WinstreakManager.Instance?.AddCoins(200); break;
                case 1: BoosterManager.Instance?.AddShield(2); break;
                case 2:
                    BoosterManager.Instance?.AddLongTongue(2);
                    BoosterManager.Instance?.AddLowGravity(2);
                    break;
                case 3: WinstreakManager.Instance?.AddCoins(1000); break;
            }

            PlayerPrefs.SetInt(KEY_CLAIMED_PREFIX + tierIndex, 1);
            PlayerPrefs.Save();
            OnPassUpdated?.Invoke();
            return true;
        }
    }
}
