using System.IO;
using UnityEngine;

namespace DataStructureDungeon.Core
{
    public class SaveSystem : MonoBehaviour
    {
        private static SaveSystem _instance;
        public static SaveSystem Instance { get { return _instance; } }

        private string saveFilePath;
        private PlayerProgress currentProgress;

        public PlayerProgress CurrentProgress => currentProgress;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(this.gameObject);
            }
            else
            {
                _instance = this;
                DontDestroyOnLoad(this.gameObject);
                saveFilePath = Application.persistentDataPath + "/playerData.json";
                LoadPlayerProgress();
            }
        }

        public void SavePlayerProgress()
        {
            string json = JsonUtility.ToJson(currentProgress, true);
            File.WriteAllText(saveFilePath, json);
            Debug.Log($"[SaveSystem] Progress saved to {saveFilePath}");
        }

        public void LoadPlayerProgress()
        {
            if (File.Exists(saveFilePath))
            {
                string json = File.ReadAllText(saveFilePath);
                currentProgress = JsonUtility.FromJson<PlayerProgress>(json);
                Debug.Log($"[SaveSystem] Progress loaded from {saveFilePath}");
            }
            else
            {
                Debug.Log("[SaveSystem] No save file found. Creating new progress.");
                currentProgress = new PlayerProgress();
                SavePlayerProgress();
            }
        }

        public void UnlockLevel(string levelId)
        {
            if (!currentProgress.unlockedLevels.Contains(levelId))
            {
                currentProgress.unlockedLevels.Add(levelId);
                SavePlayerProgress();
            }
        }
        
        public void CompleteLevel(string levelId, int scoreReward)
        {
            if (!currentProgress.completedLevels.Contains(levelId))
            {
                currentProgress.completedLevels.Add(levelId);
                currentProgress.playerScore += scoreReward;
                SavePlayerProgress();
            }
        }
    }
}
