# Technical Architecture (Unity 2.5D Prototype)

## 1. Стек и настройки проекта
- **Движок:** Unity (URP — Universal Render Pipeline, для работы Bloom/свечения неона, лазеров и слизи).
- **Физика 2.5D (КРИТИЧНО):**
  - Вся физика работает строго в **2D** (`Rigidbody2D`, `Collider2D`, `DistanceJoint2D` / `SpringJoint2D`). Это гарантирует стабильность и отсутствие багов по оси Z.
  - Визуал собирается из **3D-примитивов** (Cube, Sphere, Capsule, Cylinder) как дочерних объектов к 2D-физике.
  - Камера: перспективная (`Perspective`), смотрит сбоку (ось Z = -12..-15), плавно следит за игроком по X и Y с небольшим упреждением вперед (LookAhead).

## 2. Структура папок
Assets/_Project/
├── Art/Materials/        # URP-материалы (неон, металл, слизь, скины)
├── Prefabs/
│   ├── Player/           # ChameleonPlayer (Rigidbody2D + 3D визуал + LineRenderer)
│   ├── Environment/      # Platform, HookPoint, MovingHook, LaserHazard, GearHazard, AcidPit, ExitPortal
│   ├── Levels/           # Level_01.prefab ... Level_06.prefab
│   └── UI/               # HUD, WinPopup, RevivePopup, SkinShopPopup, LabPassPopup
├── ScriptableObjects/
│   └── Skins/            # SkinData.asset (AcidSlime, Magma, Cryo, CyberNeon, MechaChameleon)
├── Scenes/               # MainScene (единая сцена с подгрузкой префабов уровней)
└── Scripts/
    ├── Core/             # GameManager, EconomyManager, WinStreakManager, LabPassManager, SaveSystem
    ├── Level/            # LevelMeta, LevelLoader
    ├── Player/           # ChameleonController, TongueGrapple, SquashStretchVisual
    ├── Hazards/          # LaserController, GearRotator, MovingHook
    └── UI/               # HUDController, RevivePopupUI, SkinShopUI, LabPassUI

## 3. Ключевые технические требования
- **TongueGrapple.cs:**
  - Поиск ближайшего `HookPoint` в радиусе `grappleRadius` (предпочтение крюкам впереди игрока по оси X).
  - Визуал языка: `LineRenderer` с материалом из текущего `SkinData` (розовый язык или синий энергетический трос для робота), соединяющий рот персонажа и точку крюка.
  - При зацепе: включается `DistanceJoint2D` (с `maxDistanceOnly = true` или легким подтягиванием) + добавляется тангенциальная сила раскачки, чтобы персонаж не «повисал мертвым грузом».
  - Подсветка активного/доступного крюка (круговой индикатор-прицел).
- **Чекпоинт для Revive:**
  - При успешном зацепе за крюк или приземлении на платформу сохраняется `lastSafePosition`. При нажатии Revive персонаж телепортируется туда с краткой неуязвимостью (1.5 сек).
- **Поддержка Mecha-Chameleon в SkinData.cs:**
  - `SkinData` (ScriptableObject) хранит: `skinId`, `skinName`, `price`, `bodyMaterial`, `tongueMaterial`, `particleColor`, а также флаг `isRobotic` (или опциональный `visualPrefab`), который переключает сглаженную модель слайма на угловатую модель робота с визором и включает искры вместо капель слизи.
- **LabPassManager.cs:**
  - Хранит `currentXP`, `isPremiumUnlocked` и массивы флагов `claimedFree[5]`, `claimedPremium[5]`.
  - После победы на уровне начисляет `+10 XP` (или `+15 XP` при `winStreak >= 2`) и включает индикатор (красную точку) на кнопке Pass в HUD, если есть незабранная награда.
- **Конструктор уровней (`LevelMeta.cs` и `LevelLoader.cs`):**
  - Каждый уровень — отдельный префаб (`Level_01.prefab` ... `Level_06.prefab`) с компонентом `LevelMeta` (`levelNumber`, `levelName`, `isHardLevel`, `startPoint`, `exitPortal`).
  - `LevelLoader` инстанцирует нужный префаб на сцену и очищает предыдущий.
- **Изоляция данных (`SaveSystem.cs`):**
  - Весь прогресс (монеты, текущий уровень, винстрик, купленные скины, количество бустеров, прогресс Lab Pass) сохраняется в `PlayerPrefs`.

## 4. План поэтапной разработки (Milestones)
- **Этап 1 (Core):** Сцена, камера, `ChameleonPlayer` из примитивов, физика раскачки на `HookPoint`, финишный портал, проигрыш при падении.
- **Этап 2 (Hazards & Juice):** Лазеры (статичный и мигающий), шестерни, движущийся крюк, squash & stretch, частицы брызг/искр, подсветка крюка, пунктир траектории (Aim Assist).
- **Этап 3 (Meta & UI):** HUD (винстрик, прогресс-бар уровня, монеты), `WinStreakManager`, `RevivePopup`, 3 рабочих бустера, магазин из 5 скинов (включая `Mecha-Chameleon`) и `LabPassPopup`.
- **Этап 4 (Levels & Polish):** Сборка 6 уровней-префабов согласно GDD, плашка `HARD LEVEL` для 6-го уровня, настройка баланса физики и тестирование на экране 16:9.
