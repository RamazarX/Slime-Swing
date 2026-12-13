using UnityEngine;

namespace SlimeSwing.Core
{
    public static class SettingsManager
    {
        private const string KEY_SOUND = "SlimeSwing_Sound";
        private const string KEY_MUSIC = "SlimeSwing_Music";
        private const string KEY_VIBRO = "SlimeSwing_Vibro";
        private const string KEY_CONFIRM = "SlimeSwing_BoosterConfirm";
        private const string KEY_NICK = "SlimeSwing_Nickname";

        public static bool SoundOn
        {
            get => PlayerPrefs.GetInt(KEY_SOUND, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(KEY_SOUND, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool MusicOn
        {
            get => PlayerPrefs.GetInt(KEY_MUSIC, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(KEY_MUSIC, value ? 1 : 0);
                PlayerPrefs.Save();
                AudioManager.Instance?.ApplyMusicState();
            }
        }

        public static bool VibrationOn
        {
            get => PlayerPrefs.GetInt(KEY_VIBRO, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(KEY_VIBRO, value ? 1 : 0);
                PlayerPrefs.Save();
                if (value) AudioManager.Instance?.Vibrate();
            }
        }

        public static bool BoosterConfirm
        {
            get => PlayerPrefs.GetInt(KEY_CONFIRM, 0) == 1;
            set { PlayerPrefs.SetInt(KEY_CONFIRM, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static string Nickname
        {
            get => PlayerPrefs.GetString(KEY_NICK, "SlimePlayer");
            set { PlayerPrefs.SetString(KEY_NICK, value); PlayerPrefs.Save(); }
        }
    }
}
