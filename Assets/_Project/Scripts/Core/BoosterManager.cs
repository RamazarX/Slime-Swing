using System;
using UnityEngine;
using SlimeSwing.Player;

namespace SlimeSwing.Core
{
    public class BoosterManager : MonoBehaviour
    {
        private const string KEY_SHIELD = "SlimeSwing_Booster_Shield";
        private const string KEY_TONGUE = "SlimeSwing_Booster_Tongue";
        private const string KEY_GRAVITY = "SlimeSwing_Booster_Gravity";

        public static BoosterManager Instance { get; private set; }

        public int ShieldCount { get; private set; }
        public int LongTongueCount { get; private set; }
        public int LowGravityCount { get; private set; }

        public event Action OnBoostersChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            ShieldCount = PlayerPrefs.GetInt(KEY_SHIELD, 2);
            LongTongueCount = PlayerPrefs.GetInt(KEY_TONGUE, 2);
            LowGravityCount = PlayerPrefs.GetInt(KEY_GRAVITY, 2);
        }

        public bool UseShield()
        {
            if (ShieldCount <= 0) return false;
            var player = FindFirstObjectByType<ChameleonController>();
            if (player == null || !player.IsAlive) return false;

            ShieldCount--;
            player.ActivateShield();
            SaveAndNotify();
            return true;
        }

        public bool UseLongTongue()
        {
            if (LongTongueCount <= 0) return false;
            var grapple = FindFirstObjectByType<TongueGrapple>();
            if (grapple == null) return false;

            LongTongueCount--;
            grapple.ActivateLongTongue(6f); // +6 метров к дальности на текущий уровень
            SaveAndNotify();
            return true;
        }

        public bool UseLowGravity()
        {
            if (LowGravityCount <= 0) return false;
            var player = FindFirstObjectByType<ChameleonController>();
            if (player == null || !player.IsAlive) return false;

            LowGravityCount--;
            player.ActivateLowGravity(6f); // 6 секунд низкой гравитации
            SaveAndNotify();
            return true;
        }

        private void SaveAndNotify()
        {
            PlayerPrefs.SetInt(KEY_SHIELD, ShieldCount);
            PlayerPrefs.SetInt(KEY_TONGUE, LongTongueCount);
            PlayerPrefs.SetInt(KEY_GRAVITY, LowGravityCount);
            PlayerPrefs.Save();
            OnBoostersChanged?.Invoke();
        }
        public void AddShield(int amount = 1) { ShieldCount += amount; SaveAndNotify(); }
        public void AddLongTongue(int amount = 1) { LongTongueCount += amount; SaveAndNotify(); }
        public void AddLowGravity(int amount = 1) { LowGravityCount += amount; SaveAndNotify(); }

    }
}
