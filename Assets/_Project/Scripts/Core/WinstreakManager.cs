using System;
using UnityEngine;

namespace SlimeSwing.Core
{
    public class WinstreakManager : MonoBehaviour
    {
        private const string KEY_STREAK = "SlimeSwing_CurrentStreak";
        private const string KEY_BEST_STREAK = "SlimeSwing_BestStreak";
        private const string KEY_COINS = "SlimeSwing_Coins";

        public static WinstreakManager Instance { get; private set; }

        [Header("Rewards")]
        [SerializeField] private int[] levelRewards = new int[] { 20, 35, 50, 75, 100, 150 };
        [SerializeField] private int bonusCoinsPerStreak = 10;

        [Header("Save Streak")]
        [SerializeField] private int saveStreakCost = 100;

        private static bool hasUsedSaveThisRun = false;
        private int streakBeforeLoss = 0;

        public int SaveStreakCost => saveStreakCost;
        public bool CanSaveStreak => streakBeforeLoss > 0 && !hasUsedSaveThisRun;



        public int CurrentStreak { get; private set; }
        public int BestStreak { get; private set; }
        public int Coins { get; private set; }
        public int LastEarnedCoins { get; private set; }

        public event Action OnMetaUpdated;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            LoadData();
        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += HandleGameStateChanged;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= HandleGameStateChanged;
            }
        }

        private void HandleGameStateChanged(GameManager.GameState newState)
        {
            if (newState == GameManager.GameState.Won)
            {
                OnWin();
            }
            else if (newState == GameManager.GameState.GameOver)
            {
                OnLose();
            }
        }

        public void OnWin()
        {
            hasUsedSaveThisRun = false;
            streakBeforeLoss = 0;

            CurrentStreak++;
            if (CurrentStreak > BestStreak) BestStreak = CurrentStreak;

            int levelNum = LevelManager.Instance != null ? LevelManager.Instance.CurrentLevelNumber : 1;
            int idx = Mathf.Clamp(levelNum - 1, 0, levelRewards.Length - 1);
            int baseReward = levelRewards.Length > 0 ? levelRewards[idx] : 50;

            int reward = baseReward + (CurrentStreak - 1) * bonusCoinsPerStreak;
            if (CurrentStreak >= 3) reward = Mathf.RoundToInt(reward * 1.5f); // x1.5 монет на 3+ винстрике (чтобы не ломать экономику)

            LastEarnedCoins = reward;
            Coins += reward;

            SaveData();
            OnMetaUpdated?.Invoke();
        }


        public void OnLose()
        {
            streakBeforeLoss = CurrentStreak;
            CurrentStreak = 0;
            LastEarnedCoins = 0;
            SaveData();
            OnMetaUpdated?.Invoke();
        }

        public bool TrySaveStreakWithCoins()
        {
            if (!CanSaveStreak || !SpendCoins(saveStreakCost)) return false;
            RestoreStreak();
            return true;
        }

        public void SaveStreakWithAd()
        {
            if (!CanSaveStreak) return;
            // Здесь позже подключится SDK рекламы (Yandex / AdMob), пока срабатывает сразу
            RestoreStreak();
        }

        private void RestoreStreak()
        {
            CurrentStreak = streakBeforeLoss;
            streakBeforeLoss = 0;
            hasUsedSaveThisRun = true;
            SaveData();
            OnMetaUpdated?.Invoke();
        }

        public static void ResetRunSaveFlag() => hasUsedSaveThisRun = false;


        // Баффы для геймплея
        public float GetGrappleRadiusBonus() => CurrentStreak >= 1 ? 2f : 0f;
        public float GetSwingBoostMultiplier() => CurrentStreak >= 2 ? 1.2f : 1f;

        public string GetActiveBuffDescription()
        {
            if (CurrentStreak >= 3) return "BUFFS: +2m Tongue | +20% Boost | x2 Coins";
            if (CurrentStreak == 2) return "BUFFS: +2m Tongue | +20% Boost";
            if (CurrentStreak == 1) return "BUFF: +2m Tongue";
            return "Win to start Streak!";
        }

        private void LoadData()
        {
            CurrentStreak = PlayerPrefs.GetInt(KEY_STREAK, 0);
            BestStreak = PlayerPrefs.GetInt(KEY_BEST_STREAK, 0);
            Coins = PlayerPrefs.GetInt(KEY_COINS, 0);
        }

        private void SaveData()
        {
            PlayerPrefs.SetInt(KEY_STREAK, CurrentStreak);
            PlayerPrefs.SetInt(KEY_BEST_STREAK, BestStreak);
            PlayerPrefs.SetInt(KEY_COINS, Coins);
            PlayerPrefs.Save();
        }
        public bool SpendCoins(int amount)
        {
            if (Coins < amount) return false;
            Coins -= amount;
            SaveData();
            OnMetaUpdated?.Invoke();
            return true;
        }

        public void AddCoins(int amount)
        {
            Coins += amount;
            SaveData();
            OnMetaUpdated?.Invoke();
        }

    }
}
