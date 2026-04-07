using UnityEngine;
using UnityEngine.SceneManagement;
using DataStructureDungeon.Core;

namespace DataStructureDungeon.UI
{
    public class MainMenuController : MonoBehaviour
    {
        private void Awake()
        {
            // Failsafe: Ensure UI interaction components exist when this menu starts
            if (gameObject.GetComponent<UIInteractionChecker>() == null)
            {
                gameObject.AddComponent<UIInteractionChecker>();
            }
        }

        public void StartGame()
        {
            // By default, start with Level 1
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartLevel("Level_1");
            }
            else
            {
                SceneManager.LoadScene("Level_1");
            }
        }

        public void OpenLevelSelect()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToLevelSelect();
            }
            else
            {
                SceneManager.LoadScene("LevelSelect");
            }
        }

        public void QuitGame()
        {
            Debug.Log("[MainMenu] Quitting Game...");
            Application.Quit();
        }
    }
}
