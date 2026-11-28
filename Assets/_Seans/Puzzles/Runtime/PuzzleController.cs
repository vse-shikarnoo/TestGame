using System;
using Seans.Core;
using UnityEngine;

namespace Seans.Puzzles
{
    public sealed class PuzzleController : MonoBehaviour
    {
        public PuzzleStep step;
        public SessionRuntime session;
        public bool saveOnSolve = true;
        public bool writeCheckpoint = true;

        private PuzzleContext _context;
        private bool _solved;

        public PuzzleStep Step
        {
            get { return step; }
        }

        public bool IsSolved
        {
            get { return _solved; }
        }

        public event Action Solved;

        private void Awake()
        {
            if (session == null)
            {
                session = FindFirstObjectByType<SessionRuntime>();
            }
        }

        private void Start()
        {
            if (step == null || session == null)
            {
                Debug.LogError("[Seans.PuzzleController] Missing step or SessionRuntime.", this);
                return;
            }

            _context = new PuzzleContext(session.Findings);
            if (session.IsPuzzleSolved(step.puzzleId))
            {
                _solved = true;
                Solved?.Invoke();
            }
        }

        public void SubmitInput(PlayerRole side, string key, string value)
        {
            Submit(side, key, value, false);
        }

        public void SubmitSequenceInput(PlayerRole side, string key, string value)
        {
            Submit(side, key, value, true);
        }

        public void ClearSequence(PlayerRole side, string key)
        {
            if (_context != null)
            {
                _context.ClearSequence(side, key);
            }
        }

        private void Submit(PlayerRole side, string key, string value, bool append)
        {
            if (_solved || step == null || session == null)
            {
                return;
            }

            if (_context == null)
            {
                _context = new PuzzleContext(session.Findings);
            }

            if (append)
            {
                _context.AppendInput(side, key, value);
            }
            else
            {
                _context.SetInput(side, key, value);
            }

            PuzzleInputPayload payload = new PuzzleInputPayload(side, key, value);
            session.Publish(new GameEvent("puzzle.input", side, JsonUtility.ToJson(payload)));

            if (PuzzleResolver.TrySolve(step, _context))
            {
                Solve();
            }
        }

        private void Solve()
        {
            if (_solved || session == null || step == null)
            {
                return;
            }

            _solved = true;
            session.MarkPuzzleSolved(step.puzzleId);

            if (step.findingsOnSolve != null)
            {
                for (int i = 0; i < step.findingsOnSolve.Length; i++)
                {
                    FindingDefinition finding = step.findingsOnSolve[i];
                    if (finding != null)
                    {
                        session.Findings.Unlock(finding.findingId, finding.value);
                        session.Publish(new GameEvent(
                            "finding.unlocked",
                            session.State.Role,
                            JsonUtility.ToJson(new FindingRecord(finding.findingId, finding.value))));
                    }
                }
            }

            if (step.flagsOnSolve != null)
            {
                for (int i = 0; i < step.flagsOnSolve.Length; i++)
                {
                    string flag = step.flagsOnSolve[i];
                    if (!string.IsNullOrEmpty(flag))
                    {
                        session.SetFlag(flag);
                    }
                }
            }

            session.Publish(new GameEvent("puzzle.solved", session.State.Role, step.puzzleId));

            if (step.eventsOnSolve != null)
            {
                for (int i = 0; i < step.eventsOnSolve.Length; i++)
                {
                    string eventType = step.eventsOnSolve[i];
                    if (!string.IsNullOrEmpty(eventType))
                    {
                        session.Publish(new GameEvent(eventType, session.State.Role, step.puzzleId));
                    }
                }
            }

            if (saveOnSolve)
            {
                if (writeCheckpoint)
                {
                    session.SaveCheckpoint("checkpoint." + step.puzzleId);
                }
                else
                {
                    session.Save();
                }
            }

            Solved?.Invoke();
        }
    }
}
