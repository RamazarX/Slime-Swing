using System.Collections.Generic;
using UnityEngine;
using SlimeSwing.Player;
using SlimeSwing.Environment;

namespace SlimeSwing.Core
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        private struct LevelConfig
        {
            public bool hasAcid;
            public Vector2 playerStart;
            public Vector2 exitPos;
            public (Vector2 pos, float width)[] platforms;
            public Vector2[] hooks;
            public Vector2[] lasers;
            public Vector2[] saws;
        }

        private GameObject platformTemplate;
        private GameObject hookTemplate;
        private GameObject laserTemplate;
        private GameObject sawTemplate;

        private Transform templatesRoot;
        private Transform activeLevelRoot;
        private GameObject acidPit;
        private GameObject exitPortal;
        public float CurrentStartX { get; private set; }
        public float CurrentExitX { get; private set; }
        public int CurrentLevelNumber { get; private set; } = 1;
        public int TotalLevels => levels.Length;


        private readonly LevelConfig[] levels = new LevelConfig[]
        {
            // УРОВЕНЬ 1: Lab Escape — обучение языку, 1 передышка, без ловушек
            new LevelConfig
            {
                hasAcid = true,
                playerStart = new Vector2(-4f, 0.5f),
                exitPos = new Vector2(34f, 1.5f),
                platforms = new[]
                {
                    (new Vector2(-4f, -1f), 6f),
                    (new Vector2(22f, -1f), 5f), // Передышка
                    (new Vector2(34f, -1f), 5f)
                },
                hooks = new[]
                {
                    new Vector2(2f, 4.5f), new Vector2(9f, 5f), new Vector2(16f, 4.5f),
                    new Vector2(28f, 5f)
                },
                lasers = new Vector2[0],
                saws = new Vector2[0]
            },

            // УРОВЕНЬ 2: Laser Grid — знакомство с лазерами, 1 передышка
            new LevelConfig
            {
                hasAcid = true,
                playerStart = new Vector2(-4f, 0.5f),
                exitPos = new Vector2(36f, 2f),
                platforms = new[]
                {
                    (new Vector2(-4f, -1f), 5f),
                    (new Vector2(16f, -1f), 4.5f), // Передышка
                    (new Vector2(36f, -0.5f), 5f)
                },
                hooks = new[]
                {
                    new Vector2(2f, 4.8f), new Vector2(9.5f, 5.2f),
                    new Vector2(22f, 5f), new Vector2(29.5f, 5.5f)
                },
                lasers = new[] { new Vector2(6f, 1.2f), new Vector2(26f, 1.5f) },
                saws = new Vector2[0]
            },

            // УРОВЕНЬ 3: Sawblade Alley — пилы и контроль высоты, 1 передышка
            new LevelConfig
            {
                hasAcid = true,
                playerStart = new Vector2(-4f, 0.5f),
                exitPos = new Vector2(41f, 2f),
                platforms = new[]
                {
                    (new Vector2(-4f, -1f), 5f),
                    (new Vector2(22f, -1f), 4.5f), // Передышка
                    (new Vector2(41f, -0.5f), 5f)
                },
                hooks = new[]
                {
                    new Vector2(2f, 4.8f), new Vector2(9f, 5.5f), new Vector2(16f, 5f),
                    new Vector2(28f, 5.5f), new Vector2(35f, 5f)
                },
                lasers = new Vector2[0],
                saws = new[] { new Vector2(6f, 1.5f), new Vector2(13f, 2.2f), new Vector2(31.5f, 1.8f) }
            },

            // УРОВЕНЬ 4: Toxic Swing — перепад высот + лазеры и пилы, 1 передышка наверху
            new LevelConfig
            {
                hasAcid = true,
                playerStart = new Vector2(-4f, 0.5f),
                exitPos = new Vector2(48f, 2.5f),
                platforms = new[]
                {
                    (new Vector2(-4f, -1f), 5f),
                    (new Vector2(22f, 2.5f), 4.5f), // Высокая передышка
                    (new Vector2(48f, 0f), 5f)
                },
                hooks = new[]
                {
                    new Vector2(2f, 4.5f), new Vector2(9f, 6.5f), new Vector2(16f, 8.5f),
                    new Vector2(28f, 7.5f), new Vector2(35f, 5.5f), new Vector2(42f, 6f)
                },
                lasers = new[] { new Vector2(13f, 4f), new Vector2(38.5f, 1.8f) },
                saws = new[] { new Vector2(6f, 1.5f), new Vector2(32f, 2.5f) }
            },

            // УРОВЕНЬ 5: High Voltage — длинный уровень с 2 передышками
            new LevelConfig
            {
                hasAcid = true,
                playerStart = new Vector2(-4f, 0.5f),
                exitPos = new Vector2(60f, 2.5f),
                platforms = new[]
                {
                    (new Vector2(-4f, -1f), 5f),
                    (new Vector2(15f, -1f), 4f),   // Передышка 1
                    (new Vector2(41f, -0.5f), 4f), // Передышка 2
                    (new Vector2(60f, 0f), 5f)
                },
                hooks = new[]
                {
                    new Vector2(2f, 4.8f), new Vector2(9f, 5.2f),
                    new Vector2(21f, 5.5f), new Vector2(28f, 6.5f), new Vector2(35f, 5.5f),
                    new Vector2(47f, 5.5f), new Vector2(54f, 6f)
                },
                lasers = new[] { new Vector2(5.5f, 1.5f), new Vector2(50.5f, 2f) },
                saws = new[] { new Vector2(24.5f, 2f), new Vector2(31.5f, 2.5f) }
            },

            // УРОВЕНЬ 6: The Core — финальный побег, 2 передышки, комбо всех ловушек
            new LevelConfig
            {
                hasAcid = true,
                playerStart = new Vector2(-4f, 0.5f),
                exitPos = new Vector2(74f, 3f),
                platforms = new[]
                {
                    (new Vector2(-4f, -1f), 5f),
                    (new Vector2(22f, -0.5f), 4f), // Передышка 1
                    (new Vector2(48f, 1.5f), 4f),  // Передышка 2
                    (new Vector2(74f, 0.5f), 5f)
                },
                hooks = new[]
                {
                    new Vector2(2f, 4.8f), new Vector2(9f, 6f), new Vector2(16f, 5.5f),
                    new Vector2(28f, 6f), new Vector2(35f, 8f), new Vector2(42f, 7.5f),
                    new Vector2(54f, 7f), new Vector2(61f, 6.5f), new Vector2(68f, 7f)
                },
                lasers = new[] { new Vector2(5.5f, 1.5f), new Vector2(38.5f, 4f), new Vector2(64.5f, 2.5f) },
                saws = new[] { new Vector2(12.5f, 2.2f), new Vector2(31.5f, 2.8f), new Vector2(57.5f, 2.8f) }
            }
        };


        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            CaptureSceneTemplates();
        }

        private void Start()
        {
            if (SlimePassManager.Instance != null)
                SlimePassManager.Instance.OnPassUpdated += LoadSelectedLevel;

            LoadSelectedLevel();
        }

        private void OnDestroy()
        {
            if (SlimePassManager.Instance != null)
                SlimePassManager.Instance.OnPassUpdated -= LoadSelectedLevel;
        }

        private void CaptureSceneTemplates()
        {
            templatesRoot = new GameObject("LevelTemplates").transform;
            templatesRoot.gameObject.SetActive(false);

            activeLevelRoot = new GameObject("ActiveLevel").transform;
            acidPit = GameObject.Find("AcidPit");
            exitPortal = GameObject.Find("ExitPortal");

            // Собираем шаблоны из существующих на сцене объектов
            var platforms = new List<GameObject>();
            foreach (var obj in FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (obj.name.StartsWith("Platform")) platforms.Add(obj);
            }
            if (platforms.Count > 0)
            {
                platformTemplate = MakeTemplate(platforms[0], "PlatformTemplate");
                for (int i = 1; i < platforms.Count; i++) Destroy(platforms[i]);
            }

            var hooks = FindObjectsByType<HookPoint>(FindObjectsSortMode.None);
            if (hooks.Length > 0)
            {
                hookTemplate = MakeTemplate(hooks[0].gameObject, "HookTemplate");
                for (int i = 1; i < hooks.Length; i++) Destroy(hooks[i].gameObject);
            }

            var lasers = FindObjectsByType<LaserHazard>(FindObjectsSortMode.None);
            if (lasers.Length > 0)
            {
                laserTemplate = MakeTemplate(lasers[0].gameObject, "LaserTemplate");
                for (int i = 1; i < lasers.Length; i++) Destroy(lasers[i].gameObject);
            }

            var saws = FindObjectsByType<SawHazard>(FindObjectsSortMode.None);
            if (saws.Length > 0)
            {
                sawTemplate = MakeTemplate(saws[0].gameObject, "SawTemplate");
                for (int i = 1; i < saws.Length; i++) Destroy(saws[i].gameObject);
            }
        }

        private GameObject MakeTemplate(GameObject source, string templateName)
        {
            source.name = templateName;
            source.transform.SetParent(templatesRoot, false);
            return source;
        }

        public void LoadSelectedLevel()
        {
            int levelNum = SlimePassManager.Instance != null ? SlimePassManager.Instance.SelectedLevel : 1;
            LoadLevel(levelNum);
        }

        public void LoadLevel(int levelNumber)
        {
            int idx = Mathf.Clamp(levelNumber - 1, 0, levels.Length - 1);
            LevelConfig cfg = levels[idx];
            
            CurrentLevelNumber = idx + 1;
            CurrentStartX = cfg.playerStart.x;
            CurrentExitX = cfg.exitPos.x;
            // Очищаем старый уровень
            for (int i = activeLevelRoot.childCount - 1; i >= 0; i--)
                Destroy(activeLevelRoot.GetChild(i).gameObject);

            // Кислота (скрываем визуал и пузыри, но коллайдер-смерть внизу остаётся)
            if (acidPit != null)
            {
                var rend = acidPit.GetComponent<MeshRenderer>();
                if (rend != null) rend.enabled = cfg.hasAcid;
                var bubbles = acidPit.transform.Find("AcidBubbles");
                if (bubbles != null) bubbles.gameObject.SetActive(cfg.hasAcid);
            }

            // Финиш
            if (exitPortal != null)
                exitPortal.transform.position = new Vector3(cfg.exitPos.x, cfg.exitPos.y, 0f);

            // Платформы
            if (platformTemplate != null)
            {
                foreach (var p in cfg.platforms)
                {
                    var go = Instantiate(platformTemplate, new Vector3(p.pos.x, p.pos.y, 0f), Quaternion.identity, activeLevelRoot);
                    go.SetActive(true);
                    // Подгоняем ширину стола
                    Vector3 s = go.transform.localScale;
                    if (s.x > 0.01f) go.transform.localScale = new Vector3(p.width / 5f * s.x, s.y, s.z);
                }
            }

            // Крюки
            if (hookTemplate != null)
            {
                foreach (var h in cfg.hooks)
                {
                    var go = Instantiate(hookTemplate, new Vector3(h.x, h.y, 0f), Quaternion.identity, activeLevelRoot);
                    go.SetActive(true);
                }
            }

            // Лазеры
            if (laserTemplate != null)
            {
                foreach (var l in cfg.lasers)
                {
                    var go = Instantiate(laserTemplate, new Vector3(l.x, l.y, 0f), Quaternion.identity, activeLevelRoot);
                    go.SetActive(true);
                }
            }

            // Пилы
            if (sawTemplate != null)
            {
                foreach (var s in cfg.saws)
                {
                    var go = Instantiate(sawTemplate, new Vector3(s.x, s.y, 0f), Quaternion.identity, activeLevelRoot);
                    go.SetActive(true);
                }
            }

            // Перемещаем игрока на старт и сбрасываем импульс
            var player = FindFirstObjectByType<ChameleonController>();
            if (player != null)
            {
                var grapple = player.GetComponent<TongueGrapple>();
                if (grapple != null) grapple.ReleaseGrapple();

                player.transform.position = new Vector3(cfg.playerStart.x, cfg.playerStart.y, 0f);
                player.enabled = true;
                var rb = player.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.simulated = true;
                    rb.bodyType = RigidbodyType2D.Dynamic;
                    rb.linearVelocity = Vector2.zero;
                    rb.angularVelocity = 0f;
                }
            }
        }
    }
}
