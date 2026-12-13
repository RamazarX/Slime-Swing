using System;
using System.Collections.Generic;
using UnityEngine;

namespace SlimeSwing.Core
{
    public enum GameLanguage { EN, RU }

    public static class LocalizationManager
    {
        private const string KEY_LANG = "SlimeSwing_Lang";

        public static GameLanguage CurrentLanguage { get; private set; }
        public static event Action OnLanguageChanged;

        private static readonly Dictionary<string, (string en, string ru)> Dict = new()
        {
            // Главное меню и навигация
            { "PLAY", ("PLAY", "ИГРАТЬ") },
            { "SHOP", ("SHOP", "МАГАЗИН") },
            { "HOME", ("HOME", "ГЛАВНАЯ") },
            { "LEVELS", ("LEVELS", "УРОВНИ") },
            { "PASS", ("PASS", "ПАСС") },
            { "PROFILE", ("PROFILE", "ПРОФИЛЬ") },
            { "SETTINGS", ("SETTINGS", "НАСТРОЙКИ") },
            { "SET", ("SET", "НАСТР") },

            // Настройки
            { "SOUND", ("SOUND", "ЗВУК") },
            { "VIBRO", ("VIBRO", "ВИБРО") },
            { "MUSIC", ("MUSIC", "МУЗЫКА") },
            { "ON", ("ON", "ВКЛ") },
            { "OFF", ("OFF", "ВЫКЛ") },
            { "LANG", ("LANG: EN", "ЯЗЫК: RU") },

            // Магазин, уровни, пасс
            { "BOOSTERS", ("BOOSTERS", "БУСТЕРЫ") },
            { "SLIME_SKINS", ("SLIME SKINS", "СКИНЫ СЛАЙМА") },
            { "SELECT_LEVEL", ("SELECT LEVEL", "ВЫБОР УРОВНЯ") },
            { "SLIME_PASS", ("SLIME PASS", "СЛАЙМ ПАСС") },
            { "BUY", ("BUY", "КУПИТЬ") },
            { "COINS", ("COINS", "МОНЕТ") },
            { "GRAVITY", ("GRAVITY", "ГРАВИТАЦИЯ") },
            { "EQUIP", ("EQUIP", "НАДЕТЬ") },
            { "EQUIPPED", ("EQUIPPED", "НАДЕТО") },
            { "CLAIM", ("CLAIM!", "ЗАБРАТЬ!") },
            { "CLAIMED", ("CLAIMED", "ПОЛУЧЕНО") },
            { "LOCKED", ("LOCKED", "ЗАКРЫТО") },
            { "PASS_REWARD_0", ("200 COINS", "200 МОНЕТ") },
            { "PASS_REWARD_1", ("+2 SHIELDS", "+2 ЩИТА") },
            { "PASS_REWARD_2", ("+2 TNG & GRV", "+2 ЯЗЫК И ГРАВИТАЦИЯ") },
            { "PASS_REWARD_3", ("1000 COINS", "1000 МОНЕТ") },


            // HUD и экраны конца игры
            { "RESTART", ("Restart", "Рестарт") },
            { "PLAY_AGAIN", ("Play Again", "Ещё раз") },
            { "MAIN_MENU", ("Main Menu", "В меню") },
            { "GAME_OVER", ("GAME OVER", "ПОРАЖЕНИЕ") },
            { "TOTAL_WINS", ("TOTAL WINS", "ВСЕГО ПОБЕД") },
            { "CURRENT_STREAK", ("Current Streak", "Текущая серия") },
            { "MAX_STREAK", ("Max Streak Wins", "Рекорд серии") },
            { "TOTAL_COINS", ("Total Coins", "Всего монет") },
            { "SHIELD", ("SHIELD", "ЩИТ") },
            { "TONGUE", ("TONGUE", "ЯЗЫК") },
            { "LEVEL", ("LEVEL", "УРОВЕНЬ") },
            { "OPEN", ("OPEN", "ОТКРЫТ") },
            { "TIER", ("TIER", "ТИР") },
            { "NEED", ("NEED", "НУЖНО") },
            { "WINS", ("WINS", "ПОБЕД") },
            { "NEXT_LEVEL", ("Next Level", "След. уровень") },
            { "LEVEL_COMPLETE", ("LEVEL COMPLETE!", "УРОВЕНЬ ПРОЙДЕН!") },
            { "RETRY", ("Retry", "Заново") },
            { "HOOK", ("HOOK", "КРЮК") },
            { "HUD_COINS", ("COINS", "МОНЕТЫ") },
            { "HUD_STREAK", ("STREAK", "СЕРИЯ") },
            { "HUD_WIN_STREAK", ("Win to start Streak!", "Победи для серии!") },
            { "SHD_SHORT", ("SHD", "ЩИТ") },
            { "TNG_SHORT", ("TNG", "ЯЗК") },
            { "GRV_SHORT", ("GRV", "ГРВ") },
            { "RESET_PROGRESS", ("Reset Progress", "Сбросить прогресс") },
            { "RESTART_TITLE", ("RESTART LEVEL?", "ПЕРЕЗАПУСТИТЬ УРОВЕНЬ?") },
            { "RESTART_WARN", ("Your Winstreak will be reset!\nAre you sure?", "Серия побед сбросится!\nТы уверен?") },
            { "YES", ("Yes", "Да") },
            { "NO", ("Cancel", "Отмена") },
            { "PAUSE", ("PAUSE", "ПАУЗА") },
            { "RESUME", ("Resume", "Продолжить") },
            { "SAVE_STREAK_AD", ("Save Streak (Ad)", "Спасти серию (Реклама)") },
            { "SAVE_STREAK_COINS", ("Save Streak", "Спасти серию") },
            { "PROFILE_TITLE", ("PROFILE", "ПРОФИЛЬ") },
            { "PROF_PLAYER", ("Player", "Игрок") },
            { "PROF_CURR_STREAK", ("Current Streak", "Текущая серия") },
            { "PROF_MAX_STREAK", ("Max Streak Wins", "Рекорд серии") },
            { "PROF_TOTAL_COINS", ("Total Coins", "Всего монет") },
            { "SAVE_STREAK_TITLE", ("SAVE STREAK?", "СПАСТИ СЕРИЮ?") },
            { "SKIP", ("No, thanks", "Нет, спасибо") },


        };

        static LocalizationManager()
        {
            CurrentLanguage = (GameLanguage)PlayerPrefs.GetInt(KEY_LANG, (int)GameLanguage.RU);
        }

        public static void ToggleLanguage()
        {
            CurrentLanguage = CurrentLanguage == GameLanguage.RU ? GameLanguage.EN : GameLanguage.RU;
            PlayerPrefs.SetInt(KEY_LANG, (int)CurrentLanguage);
            PlayerPrefs.Save();
            OnLanguageChanged?.Invoke();
        }

        public static string Get(string key)
        {
            if (Dict.TryGetValue(key, out var pair))
                return CurrentLanguage == GameLanguage.RU ? pair.ru : pair.en;
            return key;
        }
    }
}
