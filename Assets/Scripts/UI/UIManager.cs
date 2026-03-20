using UnityEngine;
using UnityEngine.UI;
using TMPro; // Assuming TextMeshPro for modern Unity UI
using DataStructureDungeon.DataStructures;

namespace DataStructureDungeon.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject explanationPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject quizPanel;      // New for Assessment
        [SerializeField] private GameObject sandboxPanel;   // New for Learn Mode
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private CanvasGroup faderGroup; // For smooth transitions

        [Header("HUD / Persistence")]
        [SerializeField] private TextMeshProUGUI structureIndicatorText; // "Stack (LIFO)"

        [Header("Explanation Elements")]
        [SerializeField] private TextMeshProUGUI explanationTitle;
        [SerializeField] private TextMeshProUGUI explanationSummary;

        [Header("HUD Elements")]
        [SerializeField] private TextMeshProUGUI levelConceptText;
        [SerializeField] private TextMeshProUGUI currentScoreText;
        [SerializeField] private TextMeshProUGUI instructionText;

        [Header("Quiz Elements")]
        [SerializeField] private TextMeshProUGUI quizQuestionText;
        [SerializeField] private Button[] quizOptionButtons;
        [SerializeField] private TextMeshProUGUI quizFeedbackText;

        [Header("Result Elements")]
        [SerializeField] private TextMeshProUGUI resultTitleText;
        [SerializeField] private TextMeshProUGUI rewardText;
        [SerializeField] private TextMeshProUGUI conceptRecapText;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            Instance = this;
            // Depending on scene setup, this might be DontDestroyOnLoad or per-scene
        }

        private void Start()
        {
            if (Core.GameManager.Instance != null)
            {
                Core.GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
                HandleGameStateChanged(Core.GameManager.Instance.CurrentState);
            }
        }

        private void OnDestroy()
        {
            if (Core.GameManager.Instance != null)
            {
                Core.GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
            }
        }

        private void HandleGameStateChanged(Core.GameManager.GameState newState)
        {
            HideAllPanels();

            switch (newState)
            {
                case Core.GameManager.GameState.MainMenu:
                    mainMenuPanel.SetActive(true);
                    break;
                case Core.GameManager.GameState.ConceptExplanation:
                    explanationPanel.SetActive(true);
                    UpdateExplanationUI();
                    break;
                case Core.GameManager.GameState.Playing:
                    hudPanel.SetActive(true);
                    UpdateLevelInfo(Core.LevelManager.Instance.CurrentLevelData);
                    UpdateHUD();
                    break;
                case Core.GameManager.GameState.Quiz:
                    quizPanel.SetActive(true);
                    SetupQuizUI();
                    break;
                case Core.GameManager.GameState.Sandbox:
                    sandboxPanel.SetActive(true);
                    break;
                case Core.GameManager.GameState.Paused:
                    pausePanel.SetActive(true);
                    break;
                case Core.GameManager.GameState.LevelComplete:
                    resultPanel.SetActive(true);
                    break;
                case Core.GameManager.GameState.GameOver:
                    // Show game over
                    break;
            }
            
            if (faderGroup != null) StartCoroutine(FadeEffect(0, 1, 0.2f));
        }

        private System.Collections.IEnumerator FadeEffect(float start, float end, float duration)
        {
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                faderGroup.alpha = Mathf.Lerp(start, end, elapsed / duration);
                yield return null;
            }
            faderGroup.alpha = end;
        }

        public void UpdateExplanationUI()
        {
            var data = Core.LevelManager.Instance.CurrentLevelData;
            explanationTitle.text = data.concept.ToString().ToUpper();
            explanationSummary.text = data.conceptSummary;
        }

        public void UpdateLevelInfo(LevelData data)
        {
            levelConceptText.text = $"Concept: {data.concept.ToString()}";
            instructionText.text = data.instructionText;
            
            // Problem 2 Fix: Academic Indicator
            structureIndicatorText.text = $"{data.concept} ({(data.concept == DataStructureConcept.Stack ? "LIFO" : "FIFO")})";
        }

        private void UpdateHUD()
        {
            // Update score or other real-time HUD elements
        }

        // --- QUIZ LOGIC (Problem 1 Fix) ---
        private void SetupQuizUI()
        {
            var data = Core.LevelManager.Instance.CurrentLevelData;
            if (data.quiz == null || string.IsNullOrEmpty(data.quiz.question)) return;

            quizQuestionText.text = data.quiz.question;
            quizFeedbackText.text = "";

            for (int i = 0; i < quizOptionButtons.Length; i++)
            {
                if (i < data.quiz.options.Length)
                {
                    quizOptionButtons[i].gameObject.SetActive(true);
                    quizOptionButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = data.quiz.options[i];
                    int index = i; // Closure
                    quizOptionButtons[i].onClick.RemoveAllListeners();
                    quizOptionButtons[i].onClick.AddListener(() => OnQuizOptionSelected(index));
                }
                else
                {
                    quizOptionButtons[i].gameObject.SetActive(false);
                }
            }
        }

        private void OnQuizOptionSelected(int index)
        {
            var data = Core.LevelManager.Instance.CurrentLevelData;
            if (index == data.quiz.correctIndex)
            {
                quizFeedbackText.text = "<color=green>Correct!</color>";
                quizFeedbackText.gameObject.SetActive(true);
                // Delay then complete level
                Invoke("FinishLevelAfterQuiz", 1.5f);
            }
            else
            {
                string feedback = "<color=red>Wrong!</color>";
                if (!string.IsNullOrEmpty(data.quiz.explanation))
                    feedback += $"\n<size=80%>{data.quiz.explanation}</size>";
                
                quizFeedbackText.text = feedback;
                quizFeedbackText.gameObject.SetActive(true);
                
                // Record Attempt for metrics
                if (Core.LevelManager.Instance != null)
                    Core.LevelManager.Instance.RecordQuizAttempt();
            }
        }

        private void FinishLevelAfterQuiz()
        {
            Core.LevelManager.Instance.CompleteLevelFinal();
        }

        public void ShowVictoryScreen(int rewardAmount, float accuracy)
        {
            var data = Core.LevelManager.Instance?.CurrentLevelData;
            if (data == null) return;

            resultTitleText.text = "Level Complete!";
            rewardText.text = $"+{rewardAmount} Score";
            conceptRecapText.text = $"{data.conceptRecap}\n\n<color=yellow>Learning Accuracy: {accuracy:F0}%</color>";
            
            resultPanel.SetActive(true);
        }

        private void HideAllPanels()
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (explanationPanel != null) explanationPanel.SetActive(false);
            if (hudPanel != null) hudPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (resultPanel != null) resultPanel.SetActive(false);
        }

        // Button Click Handlers
        public void OnClickStart() => Core.GameManager.Instance.StartLevel("LevelSelect");
        public void OnClickBeginPuzzle() => Core.GameManager.Instance.SetState(Core.GameManager.GameState.Playing);
        public void OnClickPause() => Core.GameManager.Instance.SetState(Core.GameManager.GameState.Paused);
        public void OnClickResume() => Core.GameManager.Instance.SetState(Core.GameManager.GameState.Playing);
        public void OnClickRetry() => Core.GameManager.Instance.ReplayLevel();
        public void OnClickMenu() => Core.GameManager.Instance.ReturnToMenu();

        public void ShowFailureMessage(string hint)
        {
            instructionText.text = $"<color=red>Incorrect Action!</color>\n<size=80%>{hint}</size>";
            // Simple shake or blink could go here
        }
    }
}
