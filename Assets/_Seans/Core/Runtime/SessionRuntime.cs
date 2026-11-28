using System;
using System.Collections.Generic;
using UnityEngine;

namespace Seans.Core
{
    public sealed class SessionRuntime : MonoBehaviour
    {
        public GameSessionState State { get; private set; }
        public FindingsRegistry Findings { get; private set; }
        public EventJournal Journal { get; private set; }
        public JournalPublisher Publisher { get; private set; }
        public SaveService SaveService { get; private set; }
        public IEventTransport Transport { get; private set; }

        public event Action RoleChanged;
        public event Action<SaveData> SaveLoaded;

        private void Awake()
        {
            State = new GameSessionState();
            Findings = new FindingsRegistry();
            Journal = new EventJournal();
            Transport = new LocalEventTransport();
            Publisher = new JournalPublisher(Journal, Transport);
            SaveService = new SaveService();
            LoadSave();
        }

        private void OnDestroy()
        {
            if (Publisher != null)
            {
                Publisher.Dispose();
            }
        }

        public void SetRole(PlayerRole role)
        {
            if (State.Role == role)
            {
                return;
            }

            State.Role = role;
            RoleChanged?.Invoke();
        }

        public void ToggleRole()
        {
            SetRole(State.Role == PlayerRole.Patient ? PlayerRole.Echo : PlayerRole.Patient);
        }

        public void Publish(GameEvent gameEvent)
        {
            Publisher.Publish(gameEvent);
        }

        public bool IsPuzzleSolved(string puzzleId)
        {
            return State.IsPuzzleSolved(puzzleId);
        }

        public void MarkPuzzleSolved(string puzzleId)
        {
            State.MarkPuzzleSolved(puzzleId);
        }

        public bool HasFlag(string flag)
        {
            return State.HasFlag(flag);
        }

        public bool SetFlag(string flag)
        {
            return State.SetFlag(flag);
        }

        public bool SaveCheckpoint(string checkpointId)
        {
            State.CheckpointId = checkpointId ?? string.Empty;
            return Save();
        }

        public bool Save()
        {
            SaveData data = new SaveData
            {
                sessionId = State.SessionId,
                role = State.Role,
                trust = State.Trust,
                checkpointId = State.CheckpointId,
                solvedPuzzles = new List<string>(State.SolvedPuzzles),
                flags = new List<string>(State.Flags),
                findings = Findings.Snapshot(),
                journal = new List<GameEvent>(Journal.Events)
            };

            return SaveService.Save(data);
        }

        public bool LoadSave()
        {
            SaveData data;
            if (!SaveService.TryLoad(out data))
            {
                return false;
            }

            State.SessionId = string.IsNullOrEmpty(data.sessionId) ? State.SessionId : data.sessionId;
            State.Role = data.role;
            State.Trust = data.trust;
            State.CheckpointId = data.checkpointId ?? string.Empty;
            State.SolvedPuzzles = new List<string>(data.solvedPuzzles);
            State.Flags = new List<string>(data.flags ?? new List<string>());
            Findings.Load(data.findings);

            for (int i = 0; i < data.journal.Count; i++)
            {
                Journal.Append(data.journal[i]);
            }

            SaveLoaded?.Invoke(data);
            return true;
        }

        public void ResetSave()
        {
            SaveService.Delete();
            State = new GameSessionState();
            Findings = new FindingsRegistry();
            Journal.Clear();
            RoleChanged?.Invoke();
        }
    }
}
