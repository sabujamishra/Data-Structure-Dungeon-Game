using UnityEngine;
using UnityEngine.SceneManagement;
using System;

namespace DataStructureDungeon.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public event Action<GameState> OnGameStateChanged;

        public enum GameState
        {
            MainMenu,
            LevelSelection,
            ConceptExplanation, // New state for education panel
            Playing,
            Quiz,       // MCA Requirement: Assessment
            Sandbox,    // MCA Requirement: Learn Mode
            Paused,
            LevelComplete,
            GameOver
        }

        private GameState currentState;
        public GameState CurrentState => currentState;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        private void Start()
        {
            // Only force MainMenu state if we are actually IN the Main Menu scene
            if (SceneManager.GetActiveScene().name == "MainMenu")
            {
                SetState(GameState.MainMenu);
            }
            else
            {
                // If we are in the Dungeon scene, let the LevelManager handle the state
                Debug.Log("[GameManager] Starting in a Level scene. Waiting for LevelManager...");
            }
        }


        public void SetState(GameState newState)
        {
            if (currentState == newState) return;

            currentState = newState;
            Debug.Log($"[GameManager] GameState changed to {currentState}");
            UpdateCursorState(newState);
            OnGameStateChanged?.Invoke(currentState);
        }

        private void UpdateCursorState(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                case GameState.Sandbox:
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    break;
                default:
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;
            }
        }

        public void StartLevel(string sceneName)
        {
            SetState(GameState.Playing);
            SceneManager.LoadScene(sceneName);
        }

        public void ReplayLevel()
        {
            SetState(GameState.Playing);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void ReturnToMenu()
        {
            SetState(GameState.MainMenu);
            SceneManager.LoadScene("MainMenu");
        }

        public void ReturnToLevelSelect()
        {
            SetState(GameState.LevelSelection);
            SceneManager.LoadScene("LevelSelect");
        }
    }
}
