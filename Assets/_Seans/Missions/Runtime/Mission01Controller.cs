using System;
using System.Collections;
using System.Collections.Generic;
using Seans.Core;
using Seans.Puzzles;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Seans.Missions
{
    public sealed class Mission01Controller : MonoBehaviour
    {
        public SessionRuntime session;
        public PuzzleController mirrorPuzzle;
        public PuzzleController dresserPuzzle;
        public PuzzleController radioPuzzle;
        public PuzzleController aquariumPuzzle;

        public Mission01SymbolPlate[] symbolPlates = new Mission01SymbolPlate[0];
        public Mission01SlidingPart mirrorSlide;
        public Mission01SlidingPart drawerSlide;
        public Mission01SlidingPart doorSlide;

        public GameObject mirrorKey;
        public GameObject dresserContents;
        public Mission01DresserDial dial1;
        public Mission01DresserDial dial2;
        public GameObject radioCrank;
        public GameObject radioLamp;
        public Mission01Aquarium aquarium;
        public Mission01RadioTone radioTone;
        public Mission01EchoPanel echoPanel;

        public GameObject corridor;
        public GameObject photoHook;
        public float messageSeconds = 4.5f;

        public event Action ProgressChanged;
        public event Action MissionCompleted;

        private readonly List<string> _symbols = new List<string>();
        private readonly List<string> _melody = new List<string>();
        private bool _mirrorLocked;
        private bool _radioLocked;
        private string _message;
        private float _messageTimer;
        private bool _finaleVisible;
        private GUIStyle _messageStyle;
        private GUIStyle _finaleStyle;
        private GUIStyle _hintStyle;

        public string Message
        {
            get { return _message; }
        }

        public bool FinaleVisible
        {
            get { return _finaleVisible; }
        }

        public bool IsExitOpen
        {
            get { return HasFlag(Mission01Flags.ExitOpen); }
        }

        private void Awake()
        {
            if (session == null)
            {
                session = FindFirstObjectByType<SessionRuntime>();
            }

            Subscribe(mirrorPuzzle, OnMirrorSolved);
            Subscribe(dresserPuzzle, OnDresserSolved);
            Subscribe(radioPuzzle, OnRadioSolved);
            Subscribe(aquariumPuzzle, OnAquariumSolved);
        }

        private void Start()
        {
            RestoreState();

            if (!HasAnyProgress())
            {
                Notify("Палата №7. Осмотритесь. Tab — взгляд Эхо.", 7f);
            }
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f9Key.wasPressedThisFrame)
            {
                ResetMission();
                return;
            }

            if (_messageTimer > 0f)
            {
                _messageTimer -= Time.deltaTime;
                if (_messageTimer <= 0f)
                {
                    _message = string.Empty;
                }
            }
        }

        private void OnDestroy()
        {
            Unsubscribe(mirrorPuzzle, OnMirrorSolved);
            Unsubscribe(dresserPuzzle, OnDresserSolved);
            Unsubscribe(radioPuzzle, OnRadioSolved);
            Unsubscribe(aquariumPuzzle, OnAquariumSolved);
        }

        public bool HasFlag(string flag)
        {
            return session != null && session.HasFlag(flag);
        }

        public bool IsSolved(PuzzleController puzzle)
        {
            return puzzle != null && puzzle.IsSolved;
        }

        public void Notify(string message, float seconds = 0f)
        {
            _message = message ?? string.Empty;
            _messageTimer = seconds > 0f ? seconds : messageSeconds;
        }

        public void SubmitSymbol(string symbol, Mission01SymbolPlate plate)
        {
            if (mirrorPuzzle == null || IsSolved(mirrorPuzzle) || _mirrorLocked)
            {
                return;
            }

            if (plate != null)
            {
                plate.SetHighlighted(true);
            }

            _symbols.Add(symbol);
            mirrorPuzzle.SubmitSequenceInput(PlayerRole.Patient, "symbols", symbol);

            if (IsSolved(mirrorPuzzle))
            {
                return;
            }

            if (_symbols.Count >= 4)
            {
                _mirrorLocked = true;
                Notify("Узор гаснет. Через три секунды его можно повторить.", 3.5f);
                StartCoroutine(ResetSymbolsAfter(3f));
            }

            ProgressChanged?.Invoke();
        }

        private IEnumerator ResetSymbolsAfter(float seconds)
        {
            yield return new WaitForSeconds(seconds);

            if (mirrorPuzzle != null && IsSolved(mirrorPuzzle))
            {
                yield break;
            }

            _symbols.Clear();
            if (mirrorPuzzle != null)
            {
                mirrorPuzzle.ClearSequence(PlayerRole.Patient, "symbols");
            }

            ClearSymbolHighlights();
            _mirrorLocked = false;
            Notify("Узор снова готов. Начинайте с первого символа.", 3.5f);
            ProgressChanged?.Invoke();
        }

        private void ClearSymbolHighlights()
        {
            for (int i = 0; i < symbolPlates.Length; i++)
            {
                if (symbolPlates[i] != null)
                {
                    symbolPlates[i].SetHighlighted(false);
                }
            }
        }

        private void OnMirrorSolved()
        {
            _symbols.Clear();
            _mirrorLocked = false;
            ClearSymbolHighlights();
            if (mirrorSlide != null)
            {
                mirrorSlide.SetOpen(true);
            }

            if (mirrorKey != null)
            {
                mirrorKey.SetActive(true);
            }

            Notify("Зеркало отходит. В тайнике — ржавый ключ от комода.", 6f);
            ProgressChanged?.Invoke();
        }

        public void SubmitDial(int dialIndex, int value)
        {
            if (dresserPuzzle == null || IsSolved(dresserPuzzle))
            {
                return;
            }

            if (!HasFlag(Mission01Flags.DresserKey))
            {
                Notify("Комод заперт. Сначала найдите ключ из-под зеркала.");
                return;
            }

            string key = dialIndex == 1 ? "dial1" : "dial2";
            dresserPuzzle.SubmitInput(PlayerRole.Patient, key, value.ToString());
            ProgressChanged?.Invoke();
        }

        private void OnDresserSolved()
        {
            if (drawerSlide != null)
            {
                drawerSlide.SetOpen(true);
            }

            if (dresserContents != null)
            {
                dresserContents.SetActive(true);
            }

            Notify("Комод открыт: ноты, корм для рыб и старая фотография.", 6f);
            ProgressChanged?.Invoke();
        }

        public void TakeCrank()
        {
            if (HasFlag(Mission01Flags.RadioCrank))
            {
                return;
            }

            if (session != null)
            {
                session.SetFlag(Mission01Flags.RadioCrank);
                session.Save();
            }

            if (radioCrank != null)
            {
                radioCrank.SetActive(true);
            }

            Notify("Под половицей — ручка от радио. Теперь радио можно настроить.", 6f);
            ProgressChanged?.Invoke();
        }

        public void SubmitRadioNote(string note)
        {
            if (radioPuzzle == null || IsSolved(radioPuzzle) || _radioLocked)
            {
                return;
            }

            if (!HasFlag(Mission01Flags.RadioCrank))
            {
                Notify("У радио нет ручки. Поищите под половицей.");
                return;
            }

            if (radioTone != null)
            {
                radioTone.Play(note);
            }

            _melody.Add(note);
            radioPuzzle.SubmitSequenceInput(PlayerRole.Patient, "melody", note);

            if (IsSolved(radioPuzzle))
            {
                return;
            }

            if (_melody.Count >= 7)
            {
                _radioLocked = true;
                Notify("Мелодия сбилась. Радио замолкает на пару секунд.", 3f);
                StartCoroutine(ResetMelodyAfter(2f));
            }

            ProgressChanged?.Invoke();
        }

        private IEnumerator ResetMelodyAfter(float seconds)
        {
            yield return new WaitForSeconds(seconds);

            if (radioPuzzle != null && IsSolved(radioPuzzle))
            {
                yield break;
            }

            _melody.Clear();
            if (radioPuzzle != null)
            {
                radioPuzzle.ClearSequence(PlayerRole.Patient, "melody");
            }

            _radioLocked = false;
            Notify("Радио снова готово. Начинайте мелодию сначала.", 3.5f);
            ProgressChanged?.Invoke();
        }

        private void OnRadioSolved()
        {
            _melody.Clear();
            _radioLocked = false;
            if (radioLamp != null)
            {
                radioLamp.SetActive(true);
            }

            Notify("Радио хрипит голосом озера: «Плёнка помнит всё».", 8f);
            ProgressChanged?.Invoke();
        }

        public void SubmitAquariumFed()
        {
            if (aquariumPuzzle == null || IsSolved(aquariumPuzzle))
            {
                return;
            }

            if (!HasFlag(Mission01Flags.FishFood))
            {
                Notify("Аквариум сухой. Сначала найдите корм для рыб.");
                return;
            }

            aquariumPuzzle.SubmitInput(PlayerRole.Patient, "aquarium", "fed");
            ProgressChanged?.Invoke();
        }

        private void OnAquariumSolved()
        {
            if (aquarium != null)
            {
                aquarium.SetSolvedVisuals();
            }

            Notify("Аквариум наполняется водой. Рыба выплёвывает ключ от палаты.", 7f);
            ProgressChanged?.Invoke();
        }

        public void TryOpenExitDoor()
        {
            if (IsExitOpen)
            {
                Notify("Дверь уже открыта. В коридоре ждёт Филин.");
                return;
            }

            if (!HasFlag(Mission01Flags.RoomKey))
            {
                Notify("Дверь заперта. Ключ где-то в палате.");
                return;
            }

            if (session != null)
            {
                session.SetFlag(Mission01Flags.ExitOpen);
                session.SaveCheckpoint("checkpoint.m1.exit");
                session.Publish(new GameEvent("mission.completed", session.State.Role, "m1.awakening"));
            }

            if (doorSlide != null)
            {
                doorSlide.SetOpen(true);
            }

            if (corridor != null)
            {
                corridor.SetActive(true);
            }

            if (photoHook != null)
            {
                photoHook.SetActive(true);
            }

            Notify("Дверь открыта. На комоде в коридоре — фотография.", 7f);
            MissionCompleted?.Invoke();
            ProgressChanged?.Invoke();
        }

        public void ShowPhoto()
        {
            if (!IsExitOpen)
            {
                return;
            }

            _finaleVisible = true;
            if (session != null)
            {
                session.Publish(new GameEvent("m1.photo_viewed", session.State.Role, "photo.twins"));
            }
        }

        private void RestoreState()
        {
            if (session == null)
            {
                return;
            }

            bool mirrorSolved = session.IsPuzzleSolved(Mission01Puzzles.Mirror);
            if (mirrorSolved)
            {
                EnsureFlag(Mission01Flags.DresserKey);
            }

            if (mirrorSlide != null)
            {
                mirrorSlide.SetOpen(mirrorSolved);
            }

            if (mirrorKey != null)
            {
                mirrorKey.SetActive(mirrorSolved);
            }

            bool dresserSolved = session.IsPuzzleSolved(Mission01Puzzles.Dresser);
            if (dresserSolved)
            {
                EnsureFlag(Mission01Flags.DresserKey);
                EnsureFlag(Mission01Flags.Notes);
                EnsureFlag(Mission01Flags.FishFood);
            }

            if (drawerSlide != null)
            {
                drawerSlide.SetOpen(dresserSolved);
            }

            if (dresserContents != null)
            {
                dresserContents.SetActive(dresserSolved);
            }

            if (dial1 != null)
            {
                dial1.SetValue(dresserSolved ? 6 : 0);
            }

            if (dial2 != null)
            {
                dial2.SetValue(dresserSolved ? 4 : 0);
            }

            if (radioCrank != null)
            {
                radioCrank.SetActive(HasFlag(Mission01Flags.RadioCrank));
            }

            bool radioSolved = session.IsPuzzleSolved(Mission01Puzzles.Radio);
            if (radioSolved)
            {
                EnsureFlag(Mission01Flags.RadioCrank);
                EnsureFlag(Mission01Flags.Film);
            }

            if (radioLamp != null)
            {
                radioLamp.SetActive(radioSolved);
            }

            bool aquariumSolved = session.IsPuzzleSolved(Mission01Puzzles.Aquarium);
            if (aquariumSolved)
            {
                EnsureFlag(Mission01Flags.FishFood);
                EnsureFlag(Mission01Flags.RoomKey);
            }

            if (aquarium != null)
            {
                if (aquariumSolved)
                {
                    aquarium.SetSolvedVisuals();
                }
                else
                {
                    aquarium.ResetVisuals();
                }
            }

            bool exitOpen = HasFlag(Mission01Flags.ExitOpen);
            if (exitOpen)
            {
                EnsureFlag(Mission01Flags.RoomKey);
            }

            if (doorSlide != null)
            {
                doorSlide.SetOpen(exitOpen);
            }

            if (corridor != null)
            {
                corridor.SetActive(exitOpen);
            }

            if (photoHook != null)
            {
                photoHook.SetActive(exitOpen);
            }

            ProgressChanged?.Invoke();
        }

        private void EnsureFlag(string flag)
        {
            if (session != null && !session.HasFlag(flag))
            {
                session.SetFlag(flag);
            }
        }

        private bool HasAnyProgress()
        {
            if (session == null)
            {
                return false;
            }

            return session.IsPuzzleSolved(Mission01Puzzles.Mirror) ||
                   session.IsPuzzleSolved(Mission01Puzzles.Dresser) ||
                   session.IsPuzzleSolved(Mission01Puzzles.Radio) ||
                   session.IsPuzzleSolved(Mission01Puzzles.Aquarium) ||
                   HasFlag(Mission01Flags.RadioCrank) ||
                   HasFlag(Mission01Flags.ExitOpen);
        }

        public void ResetMission()
        {
            if (session != null)
            {
                session.ResetSave();
            }

            Scene active = SceneManager.GetActiveScene();
            if (active.buildIndex >= 0)
            {
                SceneManager.LoadScene(active.buildIndex);
            }
            else
            {
                SceneManager.LoadScene(active.name);
            }
        }

        private void OnGUI()
        {
            if (_hintStyle == null)
            {
                _hintStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 18,
                    alignment = TextAnchor.UpperRight
                };
                _hintStyle.normal.textColor = new Color(1f, 1f, 1f, 0.65f);
            }

            GUI.Label(
                new Rect(Screen.width - 430f, 10f, 420f, 28f),
                "F9 — сбросить миссию",
                _hintStyle);

            if (!string.IsNullOrEmpty(_message) && _messageTimer > 0f)
            {
                if (_messageStyle == null)
                {
                    _messageStyle = new GUIStyle(GUI.skin.label)
                    {
                        fontSize = 21,
                        alignment = TextAnchor.MiddleCenter,
                        wordWrap = true
                    };
                    _messageStyle.normal.textColor = Color.white;
                }

                Rect rect = new Rect(Screen.width * 0.5f - 440f, 26f, 880f, 64f);
                GUI.color = new Color(0f, 0f, 0f, 0.68f);
                GUI.DrawTexture(rect, Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(rect, _message, _messageStyle);
            }

            if (_finaleVisible)
            {
                DrawFinale();
            }
        }

        private void DrawFinale()
        {
            GUI.color = new Color(0f, 0f, 0f, 0.82f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            if (_finaleStyle == null)
            {
                _finaleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 23,
                    alignment = TextAnchor.UpperCenter,
                    wordWrap = true
                };
                _finaleStyle.normal.textColor = new Color(0.95f, 0.9f, 0.8f);
            }

            Rect panel = new Rect(Screen.width * 0.5f - 390f, Screen.height * 0.5f - 190f, 780f, 380f);
            GUI.color = new Color(0.08f, 0.07f, 0.06f, 0.96f);
            GUI.DrawTexture(panel, Texture2D.whiteTexture);
            GUI.color = Color.white;

            Rect title = new Rect(panel.x + 40f, panel.y + 28f, panel.width - 80f, 40f);
            GUI.Label(title, "ФОТОГРАФИЯ", _messageStyle ?? _finaleStyle);

            Rect body = new Rect(panel.x + 60f, panel.y + 84f, panel.width - 120f, 220f);
            GUI.Label(
                body,
                "Двое близнецов у озера. Лицо одного соскоблено.\n\n" +
                "Филин: «Это неважно. Ваш сеанс окончен. Отдыхайте до следующей субботы».",
                _finaleStyle);

            Rect hint = new Rect(panel.x + 40f, panel.yMax - 58f, panel.width - 80f, 30f);
            GUI.Label(hint, "F9 — пройти миссию заново", _hintStyle);
        }

        private static void Subscribe(PuzzleController puzzle, Action handler)
        {
            if (puzzle != null)
            {
                puzzle.Solved += handler;
            }
        }

        private static void Unsubscribe(PuzzleController puzzle, Action handler)
        {
            if (puzzle != null)
            {
                puzzle.Solved -= handler;
            }
        }
    }
}
