using System.Collections.Generic;
using UnityEngine;
using DataStructureDungeon.DataStructures;

namespace DataStructureDungeon.Puzzles
{
    public class QueuePuzzleController : MonoBehaviour
    {
        public static QueuePuzzleController Instance { get; private set; }

        [Header("Prefabs")]
        [SerializeField] private GameObject queueBlockPrefab;

        [Header("Setup")]
        [SerializeField] private Transform queueContainer;
        [SerializeField] private float blockSpacing = 1.2f;

        // Synchronized systems: Logical Queue and Visual List
        private Queue<string> logicalQueue = new Queue<string>();
        private List<StackBlock> visualBlocks = new List<StackBlock>(); // Reusing StackBlock for visual consistency

        private int targetDequeues = 1;
        private int currentDequeues = 0;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            Instance = this;
        }

        public void SetupQueue(List<string> blockValues, int countToWin)
        {
            ClearQueue();
            targetDequeues = countToWin;
            currentDequeues = 0;
            
            for (int i = 0; i < blockValues.Count; i++)
            {
                GameObject newBlockObj = Instantiate(queueBlockPrefab, queueContainer);
                // Linear layout for Queue (horizontal front-to-back)
                newBlockObj.transform.localPosition = new Vector3(i * blockSpacing, 0, 0);
                
                StackBlock blockScript = newBlockObj.GetComponent<StackBlock>();
                string blockID = $"Block_{i}";
                blockScript.Initialize(blockID, blockValues[i], OnBlockAnimationFinished);
                
                // Enqueue logic
                logicalQueue.Enqueue(blockID);
                visualBlocks.Add(blockScript);
            }

            UpdateFrontBlockInteractability();
        }

        public void OnBlockDequeued(StackBlock clickedBlock)
        {
            if (logicalQueue.Count == 0) return;

            string frontBlockID = logicalQueue.Peek();
            
            if (clickedBlock.BlockID == frontBlockID)
            {
                // Correct! Start Dequeue Animation
                clickedBlock.SetInteractable(false);
            }
            else
            {
                Debug.LogWarning("[QueuePuzzleController] Logic Rejection: Not the front element!");
                PuzzleSystem.Instance.ValidateAnswer("INVALID");
            }
        }

        // Called via StackBlock's OnBlockAnimationFinished or equivalent
        public void OnBlockAnimationFinished(StackBlock poppedBlock)
        {
            // 1. Dequeue from logical queue after animation completes
            logicalQueue.Dequeue();
            visualBlocks.Remove(poppedBlock);
            
            Destroy(poppedBlock.gameObject);
            
            currentDequeues++;
            
            // 2. Shift remaining blocks forward (Queues usually shift)
            ShiftBlocks();

            // 3. Check objective completion
            if (currentDequeues >= targetDequeues)
            {
                PuzzleSystem.Instance.ValidateAnswer("FRONT"); 
            }
            
            UpdateFrontBlockInteractability();
        }

        private void ShiftBlocks()
        {
            for (int i = 0; i < visualBlocks.Count; i++)
            {
                // Move each block to the next spot in line
                StartCoroutine(MoveToPosition(visualBlocks[i].transform, new Vector3(i * blockSpacing, 0, 0)));
            }
        }

        private System.Collections.IEnumerator MoveToPosition(Transform target, Vector3 newPos)
        {
            float elapsed = 0;
            float duration = 0.3f;
            Vector3 startPos = target.localPosition;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                target.localPosition = Vector3.Lerp(startPos, newPos, elapsed / duration);
                yield return null;
            }
            target.localPosition = newPos;
        }

        private void UpdateFrontBlockInteractability()
        {
            foreach (var block in visualBlocks)
            {
                block.SetInteractable(false);
            }

            // Only the front of the queue is interactable
            if (visualBlocks.Count > 0)
            {
                visualBlocks[0].SetInteractable(true);
            }
        }

        private void ClearQueue()
        {
            foreach (var block in visualBlocks)
            {
                Destroy(block.gameObject);
            }
            visualBlocks.Clear();
            logicalQueue.Clear();
        }
    }
}
