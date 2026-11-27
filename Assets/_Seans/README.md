# «Сеанс» — каркас прототипа

Этот каталог содержит технический каркас вертикального среза. Пока это серый бокс, а не финальная игра.

## Структура

- `Core/Runtime` — журнал событий, реестр находок, сейв, роли.
- `Puzzles/Runtime` — шаги пазлов на ScriptableObject, верификаторы, контроллер.
- `UI/Runtime` — переключение ролей, экран Эхо, журнал.
- `Missions/Runtime` — демо-контроллер Пациента и рубильник.
- `Missions/Editor` — генератор демо-сцены и меню.
- `Tests/EditMode` — юнит-тесты ядра и пазлов.

## Зависимости сборок

`Seans.Core` ← `Seans.Puzzles` ← `Seans.UI` ← `Seans.Missions`

`Seans.Missions.Editor` и `Seans.Tests.EditMode` — отдельные сборки. Сборки `_Seans` не попадают в `Assembly-CSharp` автоматически.

## Демо-сцена

Меню: `Seans → Bootstrap → Build Demo Scene`.

Сцена: `Assets/_Seans/Missions/Demo/Scenes/Demo_TwoWorlds.unity`.

Управление:

- `WASD` — движение, мышь — обзор.
- `E` — взаимодействие (рубильник у Пациента, защёлка у Эхо).
- `Tab` — переключение роли (hot-seat).
- `Esc` — освободить курсор; клик — вернуть захват.
- `F9` — удалить сейв и перезапустить демо.

Пазл: Эхо открывает защёлку в 1932-м, Пациент включает рубильник в 1972-м. Решение требует обоих входов. После решения включается свет, появляется находка и сохраняется чекпоинт.

Удалить сейв: `Seans → Bootstrap → Delete Save` в верхнем меню Unity или клавиша `F9` в игре (с перезапуском сцены). Файл сейва: `Application.persistentDataPath/seans_save.json`.

## Тесты

EditMode-тесты запускаются через Unity Test Runner или batchmode:

```
Unity.exe -batchmode -nographics -projectPath <project> -runTests -testPlatform EditMode -testResults <results.xml> -logFile <log>
```

## Поток событий

1. Ввод пазла → `PuzzleController.SubmitInput`.
2. Событие `puzzle.input` уходит в `SessionRuntime.Publish`.
3. `LocalEventTransport` доставляет его в `EventJournal`.
4. `EventJournal` применяет событие ровно один раз по `id`.
5. При решении публикуются `puzzle.solved`, `finding.unlocked` и события шага.
6. `SessionRuntime` сохраняет чекпоинт в JSON.

Позже `LocalEventTransport` заменяется на NGO-адаптер; пазлы и UI не меняются.

## Код-стандарт (кратко)

- Публичные поля — только для wiring в Inspector; логика — в методах.
- Никаких `Find` в `Update`; ссылки прокидываются через bootstrap.
- События — только через `SessionRuntime.Publish`.
- Новые зависимости — только по цепочке сборок; обратные ссылки запрещены.
- Верификаторы пазлов — чистые функции, покрываются EditMode-тестами.

## Дальше

- Полноценный контроллер Пациента (Input Actions, прыжок, бег).
- Сетевой адаптер NGO + Steam.
- Четыре пазла миссии 1.
- Архив Эхо с drag-and-drop документов.
- Локализация, арт, звук.
