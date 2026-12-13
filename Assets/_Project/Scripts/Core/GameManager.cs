using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SlimeSwing.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public enum GameState { Playing, Won, GameOver }

        [Header("State")]
        [SerializeField] private GameState currentState = GameState.Playing;
        [SerializeField] private bool autoRestartOnDeathOrWin = false; // Disabled by user request
        [SerializeField] private float restartDelay = 1.5f;

        private float levelTimer = 0f;
        private bool isTimerRunning = false;

        public GameState CurrentState => currentState;
        public float LevelTimer => levelTimer;

        public event Action<GameState> OnStateChanged;
        public event Action<float> OnTimerUpdated;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            StartLevel();
        }

        private void Update()
        {
            if (isTimerRunning)
            {
                levelTimer += Time.deltaTime;
                OnTimerUpdated?.Invoke(levelTimer);
            }

            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartLevel();
            }
        }

        public void StartLevel()
        {
            currentState = GameState.Playing;
            levelTimer = 0f;
            isTimerRunning = true;
            OnStateChanged?.Invoke(currentState);
        }

        public void OnPlayerDied()
        {
            if (currentState != GameState.Playing) return;
            currentState = GameState.GameOver;
            isTimerRunning = false;
            Debug.Log("[GameManager] Player died!");
            OnStateChanged?.Invoke(currentState);

            if (autoRestartOnDeathOrWin)
            {
                Invoke(nameof(RestartLevel), restartDelay);
            }
            AudioManager.Instance?.PlayLose();
            AudioManager.Instance?.Vibrate();
        }

        public void OnLevelCompleted()
        {
            if (currentState != GameState.Playing) return;
            currentState = GameState.Won;
            isTimerRunning = false;
            Debug.Log($"[GameManager] Level Completed in {levelTimer:F2} seconds!");
            OnStateChanged?.Invoke(currentState);
            if (autoRestartOnDeathOrWin)
            {
                Invoke(nameof(RestartLevel), restartDelay + 0.5f);
            }
            AudioManager.Instance?.PlayWin();

        }

        public void RestartLevel()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(activeScene.buildIndex);
        }
        public void ReturnToMenu()
        {
            isTimerRunning = false;
            Time.timeScale = 0f; // Останавливаем физику, чтобы слайм не падал в кислоту на фоне меню
        }

    }
}

