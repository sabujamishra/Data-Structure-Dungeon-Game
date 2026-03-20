using System.Collections.Generic;
using UnityEngine;
using DataStructureDungeon.DataStructures;

namespace DataStructureDungeon.Puzzles
{
    public class StackPuzzleController : MonoBehaviour
    {
        public static StackPuzzleController Instance { get; private set; }

        [Header("Prefabs")]
        [SerializeField] private GameObject stackBlockPrefab;

        [Header("Setup")]
        [SerializeField] private Transform stackContainer;
        [SerializeField] private float blockHeightOffset = 1.2f;

        // Problem 3 Fix: Maintain an actual logical stack alongside visuals
        private Stack<string> logicalStack = new Stack<string>();
        private Stack<StackBlock> visualStack = new Stack<StackBlock>();

        private int targetPops = 1;
        private int currentPops = 0;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            Instance = this;
        }

        public void SetupStack(List<string> blockValues, int countToWin)
        {
            ClearStack();
            targetPops = countToWin;
            currentPops = 0;
            
            for (int i = 0; i < blockValues.Count; i++)
            {
                GameObject newBlockObj = Instantiate(stackBlockPrefab, stackContainer);
                newBlockObj.transform.localPosition = new Vector3(0, i * blockHeightOffset, 0);
                
                StackBlock blockScript = newBlockObj.GetComponent<StackBlock>();
                string blockID = $"Block_{i}";
                blockScript.Initialize(blockID, blockValues[i], OnBlockAnimationFinished);
                
                // Push to both stacks
                logicalStack.Push(blockID);
                visualStack.Push(blockScript);
            }

            UpdateTopBlockInteractability();
        }

        // Called when the block finishes its animation
        public void OnBlockPopped(StackBlock clickedBlock)
        {
            if (logicalStack.Count == 0) return;

            string topBlockID = logicalStack.Peek();
            
            if (clickedBlock.BlockID == topBlockID)
            {
                // Correct! The block starts its animation.
                // We do NOT pop the logical stack yet to ensure we don't allow 
                // multiple clicks or logic desync during the animation.
                clickedBlock.SetInteractable(false); // Immediate lock
            }
            else
            {
                Debug.LogWarning("[StackPuzzleController] Logic Rejection: Not the top element!");
                PuzzleSystem.Instance.ValidateAnswer("INVALID");
            }
        }

        // Called when the block finishes its animation (Problem 4 Fix)
        public void OnBlockAnimationFinished(StackBlock poppedBlock)
        {
            // 1. Pop from logical stack only after animation matches
            logicalStack.Pop();
            visualStack.Pop();
            
            Destroy(poppedBlock.gameObject);
            
            currentPops++;
            
            // 2. Check objective completion (Problem 5 Fix)
            if (currentPops >= targetPops)
            {
                // Logic check against keyword
                PuzzleSystem.Instance.ValidateAnswer("TOP"); 
            }
            
            UpdateTopBlockInteractability();
        }

        private void UpdateTopBlockInteractability()
        {
            // Set all visual blocks to inactive interactability
            foreach (var block in visualStack)
            {
                block.SetInteractable(false);
            }

            // Only the top visual block is interactable
            if (visualStack.Count > 0)
            {
                visualStack.Peek().SetInteractable(true);
            }
        }

        private void ClearStack()
        {
            while (visualStack.Count > 0)
            {
                Destroy(visualStack.Pop().gameObject);
            }
            logicalStack.Clear();
        }
    }
}
