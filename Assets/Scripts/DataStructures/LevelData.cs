using UnityEngine;

namespace DataStructureDungeon.DataStructures
{
    public enum DataStructureConcept { Stack, Queue, Array, Tree, Graph }
    public enum PuzzleType { Sorting, Traversal, Insertion, Deletion, StackPop, StackPush, QueueEnqueue, QueueDequeue }

    [System.Serializable]
    public class QuizQuestion
    {
        public string question;
        public string[] options;
        public int correctIndex;
        public string explanation;
    }

    [CreateAssetMenu(fileName = "NewLevel", menuName = "Data Structure Dungeon/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("Level Identification")]
        public string levelID;
        public string nextLevelID;
        public string sceneName;

        [Header("Concept Details")]
        public DataStructureConcept concept;
        public PuzzleType puzzleType;
        [TextArea(3, 5)] public string conceptSummary;

        [Header("Level Content")]
        [TextArea(3, 5)] public string instructionText;
        public string[] initialData; // Pre-fill the structure

        [Header("Educational Feedback")]
        [TextArea(2, 3)] public string failureHint;

        [Header("Puzzle Objective")]
        public int targetCount;
        public string correctAnswerKeyword; // "TOP", "FRONT", etc.
        [TextArea(3, 5)] public string conceptRecap; // Final reinforcement on win

        [Header("Assessment (MCA Requirement)")]
        public QuizQuestion quiz;

        [Header("Rewards")]
        public int reward;
    }
}
