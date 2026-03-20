using UnityEngine;
using UnityEngine.EventSystems;
using TMPro; // Use TextMeshPro for 3D Text labels
using System.Collections;

namespace DataStructureDungeon.Puzzles
{
    [RequireComponent(typeof(Collider))]
    public class StackBlock : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI Elements (3D TextMeshPro)")]
        [SerializeField] private TextMeshPro valueLabel;
        
        [Header("Visuals")]
        [SerializeField] private MeshRenderer blockRenderer;
        [SerializeField] private Material defaultMaterial;
        [SerializeField] private Material highlightMaterial;
        [SerializeField] private Material disabledMaterial;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip popSound;

        [Header("Animation Settings")]
        [SerializeField] private float popHeight = 2.0f;
        [SerializeField] private float popDuration = 0.5f;

        private void Awake()
        {
            // Problem Fix: Ensure AudioSource is available
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null)
                {
                    audioSource = gameObject.AddComponent<AudioSource>();
                    audioSource.playOnAwake = false;
                    audioSource.spatialBlend = 0; // 2D sound for clarity
                }
            }
        }

        public string BlockID { get; private set; }
        private bool isTopBlock = false;

        private System.Action<StackBlock> onAnimationFinished;

        public void Initialize(string id, string displayValue, System.Action<StackBlock> onFinishedCallback = null)
        {
            BlockID = id;
            onAnimationFinished = onFinishedCallback;
            if (valueLabel != null)
                valueLabel.text = displayValue;
            
            SetInteractable(false); // Default to false until positioned
        }

        public void SetInteractable(bool isTop)
        {
            isTopBlock = isTop;
            if (blockRenderer != null)
            {
                blockRenderer.material = isTop ? defaultMaterial : disabledMaterial;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!isTopBlock) 
            {
                Debug.Log($"[StackBlock] {BlockID} Hover rejected: Not the top block.");
                return;
            }
            
            Debug.Log($"[StackBlock] {BlockID} Hover entered! Renderer: {blockRenderer != null}, Material: {highlightMaterial != null}");
            if (blockRenderer != null && highlightMaterial != null)
            {
                blockRenderer.material = highlightMaterial;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!isTopBlock) return;

            if (blockRenderer != null && defaultMaterial != null)
            {
                blockRenderer.material = defaultMaterial;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!isTopBlock)
            {
                Debug.Log("[StackBlock] Cannot interact. This is not the top block!");
                // Optionally play an error sound or shake animation here
                return;
            }

            Debug.Log($"[StackBlock] Block {BlockID} clicked (Popped).");
            
            // Start the polish animation
            StartCoroutine(PopAnimation());
        }

        public void PlayPopSound()
        {
            if (audioSource != null && popSound != null)
            {
                audioSource.PlayOneShot(popSound);
            }
            else if (popSound == null)
            {
                Debug.LogWarning($"[StackBlock] popSound is missing on block {BlockID}! Please assign 'pop.mp3' in the Inspector.");
            }
        }

        private IEnumerator PopAnimation()
        {
            // 1. Play Sound
            PlayPopSound();

            Vector3 startPos = transform.localPosition;
            Vector3 endPos = startPos + Vector3.up * popHeight;
            float elapsed = 0;

            // 2. Upward Motion and Fade
            while (elapsed < popDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / popDuration;
                
                // Move up
                transform.localPosition = Vector3.Lerp(startPos, endPos, t);
                
                // Fade out (requires Transparent/Fade shader on material)
                if (blockRenderer != null)
                {
                    Color color = blockRenderer.material.color;
                    color.a = Mathf.Lerp(1, 0, t);
                    blockRenderer.material.color = color;
                }

                yield return null;
            }

            // 3. Notify controller after animation
            if (onAnimationFinished != null)
            {
                onAnimationFinished(this);
            }
            else if (StackPuzzleController.Instance != null)
            {
                StackPuzzleController.Instance.OnBlockAnimationFinished(this);
            }
            else if (QueuePuzzleController.Instance != null)
            {
                QueuePuzzleController.Instance.OnBlockAnimationFinished(this);
            }
        }
    }
}
