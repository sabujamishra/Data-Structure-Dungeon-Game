using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DataStructureDungeon.DataStructures;

namespace DataStructureDungeon.Puzzles
{
    public class SandboxController : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private GameObject blockPrefab;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private float verticalOffset = 1.1f;

        [Header("UI References")]
        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private TextMeshProUGUI structureTypeLabel;
        [SerializeField] private TextMeshProUGUI historyLogText;

        // The active logical structures for visualization
        private Stack<string> sandboxStack = new Stack<string>();
        private Queue<string> sandboxQueue = new Queue<string>();
        private List<GameObject> visualBlocks = new List<GameObject>();
        private List<string> historyLog = new List<string>();

        private DataStructureConcept currentMode = DataStructureConcept.Stack;

        private void Start()
        {
            UpdateModeLabel();
        }

        public void SwitchToStack() { currentMode = DataStructureConcept.Stack; ClearAll(); UpdateModeLabel(); }
        public void SwitchToQueue() { currentMode = DataStructureConcept.Queue; ClearAll(); UpdateModeLabel(); }

        private void UpdateModeLabel()
        {
            structureTypeLabel.text = $"Active Structure: {currentMode} ({(currentMode == DataStructureConcept.Stack ? "LIFO" : "FIFO")})";
        }

        public void PushElement()
        {
            string value = string.IsNullOrEmpty(inputField.text) ? "Item" : inputField.text;
            
            if (currentMode == DataStructureConcept.Stack)
                DataStructuresLogic.StackPush(sandboxStack, value);
            else
                DataStructuresLogic.QueueEnqueue(sandboxQueue, value);
            
            LogOperation($"Push({value})");

            GameObject newBlock = Instantiate(blockPrefab, spawnPoint);
            visualBlocks.Add(newBlock);
            
            UpdateVisualization();
            inputField.text = "";
        }

        public void PopElement()
        {
            if (currentMode == DataStructureConcept.Stack)
            {
                if (sandboxStack.Count == 0) return;
                string val = DataStructuresLogic.StackPop(sandboxStack);
                LogOperation($"Pop() -> {val}");
            }
            else
            {
                if (sandboxQueue.Count == 0) return;
                string val = DataStructuresLogic.QueueDequeue(sandboxQueue);
                LogOperation($"Dequeue() -> {val}");
            }

            if (visualBlocks.Count == 0) return;

            // In simulation, we remove the visual block corresponding to the operation
            int indexToRemove = (currentMode == DataStructureConcept.Stack) ? visualBlocks.Count - 1 : 0;
            GameObject blockToRemove = visualBlocks[indexToRemove];
            visualBlocks.RemoveAt(indexToRemove);
            
            StartCoroutine(SimplePopEffect(blockToRemove));
            UpdateVisualization();
        }

        private void UpdateVisualization()
        {
            string[] items = (currentMode == DataStructureConcept.Stack) ? sandboxStack.ToArray() : sandboxQueue.ToArray();
            
            // Note: Stack.ToArray() returns items in pop order (top first)
            // For visualization we might want to reverse or handle indexing
            
            for (int i = 0; i < visualBlocks.Count; i++)
            {
                visualBlocks[i].transform.localPosition = new Vector3(0, i * verticalOffset, 0);
                string val = (currentMode == DataStructureConcept.Stack) ? items[items.Length - 1 - i] : items[i];
                
                string labelPrefix = "";
                if (currentMode == DataStructureConcept.Stack)
                {
                    if (i == visualBlocks.Count - 1) labelPrefix = "[TOP] ";
                }
                else
                {
                    if (i == 0) labelPrefix = "[FRONT] ";
                    else if (i == visualBlocks.Count - 1) labelPrefix = " [REAR]";
                }

                visualBlocks[i].GetComponentInChildren<TextMeshPro>().text = $"{labelPrefix}{val}";
            }
        }

        private System.Collections.IEnumerator SimplePopEffect(GameObject block)
        {
            // Problem Fix: Play sound in sandbox mode
            StackBlock blockScript = block.GetComponent<StackBlock>();
            if (blockScript != null)
            {
                blockScript.PlayPopSound();
            }

            float elapsed = 0;
            Vector3 startPos = block.transform.localPosition;
            while (elapsed < 0.5f)
            {
                elapsed += Time.deltaTime;
                block.transform.localPosition = startPos + Vector3.up * (elapsed * 2);
                yield return null;
            }
            Destroy(block);
        }

        public void ClearAll()
        {
            foreach (var b in visualBlocks) if(b != null) Destroy(b);
            visualBlocks.Clear();
            sandboxStack.Clear();
            sandboxQueue.Clear();
            historyLog.Clear();
            if (historyLogText != null) historyLogText.text = "Operations History:\n---";
        }

        private void LogOperation(string log)
        {
            historyLog.Insert(0, log); // Newest at top
            if (historyLog.Count > 10) historyLog.RemoveAt(10);
            
            if (historyLogText != null)
            {
                historyLogText.text = "Operations History:\n" + string.Join("\n", historyLog);
            }
        }
    }
}
