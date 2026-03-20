using UnityEngine;
using UnityEngine.SceneManagement;
using DataStructureDungeon.DataStructures;

namespace DataStructureDungeon.Core
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [SerializeField] private LevelData currentLevelData;
        public LevelData CurrentLevelData => currentLevelData;

        // References to local scene objects
        [SerializeField] private Transform playerSpawnPoint;
        [SerializeField] private GameObject puzzleContainer;

        // Measurable Learning Metrics
        private int puzzleAttempts = 1; 
        private int quizAttempts = 1;
        public int PuzzleAttempts => puzzleAttempts;
        public int QuizAttempts => quizAttempts;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            Instance = this;
            // Level manager is unique per scene, NOT DontDestroyOnLoad
        }

        private void Start()
        {
            // If level data is already assigned (manual start), initialize it.
            // Otherwise, typically loaded via LoadLevelByID
            if (currentLevelData != null)
                InitializeLevel();
        }

        public void LoadLevelByID(string levelID)
        {
            if (string.IsNullOrEmpty(levelID))
            {
                Debug.LogError("[LevelManager] LoadLevelByID called with null or empty ID.");
                return;
            }

            LevelData data = Resources.Load<LevelData>("Levels/" + levelID);
            if (data != null)
            {
                currentLevelData = data;
                if (!string.IsNullOrEmpty(data.sceneName))
                {
                    SceneManager.LoadScene(data.sceneName);
                }
                else
                {
                    Debug.LogError($"[LevelManager] Scene name is missing in LevelData '{levelID}'.");
                }
            }
            else
            {
                Debug.LogError($"[LevelManager] CRITICAL: LevelData '{levelID}' not found in Resources/Levels/");
            }
        }

        private void InitializeLevel()
        {
            if (currentLevelData == null)
            {
                Debug.LogWarning("[LevelManager] No LevelData assigned. Start failed.");
                return;
            }

            Debug.Log($"[LevelManager] Initializing Level: {currentLevelData.levelID} | Concept: {currentLevelData.concept}");

            // Start with the Education Panel
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameManager.GameState.ConceptExplanation);
            }
            else
            {
                Debug.LogError("[LevelManager] GameManager Instance is missing!");
            }

            // Inform UIManager about the level info
            if (UI.UIManager.Instance != null)
                UI.UIManager.Instance.UpdateLevelInfo(currentLevelData);

            // Tell PuzzleSystem to build the puzzle logic
            if (Puzzles.PuzzleSystem.Instance != null)
                Puzzles.PuzzleSystem.Instance.SetupPuzzle(currentLevelData, puzzleContainer);
            else
                Debug.LogError("[LevelManager] PuzzleSystem Instance is missing!");
        }

        public void CompleteLevel()
        {
            if (currentLevelData == null) return;

            Debug.Log("[LevelManager] Puzzle Complete! Moving to Quiz Assessment.");
            
            // Transition to Quiz instead of immediate finish
            if (GameManager.Instance != null)
                GameManager.Instance.SetState(GameManager.GameState.Quiz);
        }

        public void CompleteLevelFinal()
        {
            Debug.Log("[LevelManager] Quiz Passed. Level Fully Completed!");

            if (!string.IsNullOrEmpty(currentLevelData.nextLevelID))
            {
                if (SaveSystem.Instance != null)
                    SaveSystem.Instance.UnlockLevel(currentLevelData.nextLevelID);
            }

            if (SaveSystem.Instance != null)
                SaveSystem.Instance.CompleteLevel(currentLevelData.levelID, currentLevelData.reward);
            
            if (GameManager.Instance != null)
                GameManager.Instance.SetState(GameManager.GameState.LevelComplete);
            
            if (UI.UIManager.Instance != null)
            {
                float accuracy = CalculateAccuracy();
                UI.UIManager.Instance.ShowVictoryScreen(currentLevelData.reward, accuracy);
            }
        }

        public void RecordPuzzleAttempt() => puzzleAttempts++;
        public void RecordQuizAttempt() => quizAttempts++;

        private float CalculateAccuracy()
        {
            float totalAttempts = puzzleAttempts + quizAttempts;
            return (2.0f / totalAttempts) * 100f;
        }
    }
}
