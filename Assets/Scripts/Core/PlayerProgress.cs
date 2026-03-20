using System.Collections.Generic;

namespace DataStructureDungeon.Core
{
    [System.Serializable]
    public class PlayerProgress
    {
        public int playerScore;
        public List<string> unlockedLevels;
        public List<string> completedLevels;
        
        public PlayerProgress()
        {
            playerScore = 0;
            unlockedLevels = new List<string> { "Level_1_Stack" }; // Default first level
            completedLevels = new List<string>();
        }
    }
}
