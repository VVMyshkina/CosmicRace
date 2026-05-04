# Orbit Drift

Проект для учебного задания — Unity 6, URP 2D, New Input System.

## Первый запуск

### 1. Открыть проект

```
Unity Hub → Open → выбрать папку CosmicRace
```

Подождать импорт ассетов.

### 2. Создать сцены

В Unity открыть меню **OrbitDrift** (верхняя панель):

```
OrbitDrift → Setup Main Menu Scene
OrbitDrift → Setup Level 1 Scene
OrbitDrift → Setup Level 2 Scene
OrbitDrift → Setup Level 3 Scene
OrbitDrift → Add All Scenes to Build Settings
```

> ⚠️ Без последнего шага кнопки «Заново» и «Далее» не работают

### 3. Запустить

Открыть `Assets/Scenes/Level_01.unity` → нажать **Play**.

---

## Управление

| Клавиши | Действие |
|---------|----------|
| **W** / **↑** | Тяга вверх |
| **S** / **↓** | Тяга вниз |
| **A** / **←** | Тяга влево |
| **D** / **→** | Тяга вправо |
| **Мышь** | Поворот корабля (нос смотрит на курсор) |

Тяга расходует топливо. При нулевом топливе двигатель отключается — корабль продолжает лететь по инерции.

---

## Механики

- **Гравитация астероидов** — крупные астероиды притягивают корабль (F = G/r²). Чем ближе, тем сильнее.
- **Инерция** — корабль не останавливается сам по себе, скорость нужно гасить контртягой.
- **Топливо** — ограничено. На каждом уровне его меньше.
- **Цель** — долететь до зелёной станции (UFO).

### Типы астероидов

| Тип | Цвет | Гравитация |
|-----|------|-----------|
| Giant | коричневый, крупный | очень сильная |
| GravLarge | серый, крупный | сильная |
| GravMedium | коричневый, средний | слабая |
| Rocky | серый, мелкий | нет |
| Pebble | тёмный, крошечный | нет |

---

## Структура проекта

```
Assets/
├── Scenes/          — Level_01, Level_02, Level_03, MainMenu
├── Scripts/
│   ├── Core/        — GameManager, LevelManager, BoundaryKill, ExplosionController
│   ├── Player/      — ShipController, FuelSystem, ThrusterSystem
│   ├── Physics/     — GravityField
│   ├── Asteroids/   — AsteroidBehaviour
│   ├── Station/     — OrbitalStation
│   ├── Camera/      — CameraController
│   ├── UI/          — HUDController, LevelResultUI, MainMenuController
│   └── Editor/      — OrbitDriftSetup (генератор сцен)
├── Sprites/
│   ├── PNG/         — Space Shooter Redux (Kenney, CC0)
│   └── Backgrounds/
└── Prefabs/
    └── Effects/     — ExplosionPrefab (20-кадровая анимация огня)
```

---

## Сборка (Build)

```
File → Build Settings
  → выбрать платформу (PC, Mac & Linux Standalone)
  → Build And Run
```

Сцены должны быть добавлены через `OrbitDrift → Add All Scenes to Build Settings`.

---

## Ассеты

- **Space Shooter Redux** — [kenney.nl](https://kenney.nl/assets/space-shooter-redux), лицензия CC0 (Public Domain)
