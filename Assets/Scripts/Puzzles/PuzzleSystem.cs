using UnityEngine;
using System;
using System.Collections.Generic;
using DataStructureDungeon.DataStructures;
using DataStructureDungeon.UI;

namespace DataStructureDungeon.Puzzles
{
    public class PuzzleSystem : MonoBehaviour
    {
        public static PuzzleSystem Instance { get; private set; }

        public event Action<bool> OnPuzzleValidationComplete;
        public event Action OnPuzzleSuccess;
        public event Action OnPuzzleFail;

        private LevelData currentLevelData;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            Instance = this;
        }

        public void SetupPuzzle(LevelData data, GameObject puzzleContainer)
        {
            if (data == null)
            {
                Debug.LogError("[PuzzleSystem] SetupPuzzle called with null LevelData.");
                return;
            }

            currentLevelData = data;
            Debug.Log($"[PuzzleSystem] Setting up {data.puzzleType} puzzle for {data.concept}");

            List<string> puzzleInitData = new List<string>();
            if (data.initialData != null && data.initialData.Length > 0)
            {
                puzzleInitData.AddRange(data.initialData);
            }
            else
            {
                // Fallback if no initial data provided
                puzzleInitData = new List<string> { "Block A", "Block B", "Block C" };
            }

            if (data.concept == DataStructureConcept.Stack)
            {
                if (StackPuzzleController.Instance != null)
                {
                    StackPuzzleController.Instance.SetupStack(puzzleInitData, data.targetCount);
                }
                else
                {
                    Debug.LogError("[PuzzleSystem] StackPuzzleController Instance missing in scene!");
                }
            }
            else if (data.concept == DataStructureConcept.Queue)
            {
                if (QueuePuzzleController.Instance != null)
                {
                    QueuePuzzleController.Instance.SetupQueue(puzzleInitData, data.targetCount);
                }
                else
                {
                    Debug.LogError("[PuzzleSystem] QueuePuzzleController Instance missing in scene!");
                }
            }
        }

        public void ValidateAnswer(string playerInput)
        {
            if (currentLevelData == null)
            {
                Debug.LogWarning("[PuzzleSystem] Cannot validate, no active LevelData.");
                return;
            }

            // Lock: Compare against the keyword defined in the LevelData ScriptableObject
            bool isCorrect = (playerInput.Trim().ToUpper() == currentLevelData.correctAnswerKeyword.Trim().ToUpper());

            Debug.Log($"[PuzzleSystem] Validating... Input: {playerInput} | Expected: {currentLevelData.correctAnswerKeyword} | Result: {isCorrect}");

            OnPuzzleValidationComplete?.Invoke(isCorrect);

            if (isCorrect)
            {
                OnPuzzleSuccess?.Invoke();
                if (Core.LevelManager.Instance != null)
                    Core.LevelManager.Instance.CompleteLevel();
            }
            else
            {
                OnPuzzleFail?.Invoke();
                Debug.Log("[PuzzleSystem] Incorrect! Try again.");
                
                if (Core.LevelManager.Instance != null)
                {
                    Core.LevelManager.Instance.RecordPuzzleAttempt();
                    
                    if (UIManager.Instance != null && !string.IsNullOrEmpty(currentLevelData.failureHint))
                    {
                        UIManager.Instance.ShowFailureMessage(currentLevelData.failureHint);
                    }
                }
            }
        }
    }
}
