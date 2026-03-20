using UnityEngine;
using UnityEngine.InputSystem;

namespace DataStructureDungeon.Puzzles
{
    public class InteractionSystem : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float interactRange = 10f;
        [SerializeField] private LayerMask interactableLayer;
        
        private Camera mainCam;
        private StackBlock currentHoveredBlock;

        private void Start()
        {
            mainCam = Camera.main;
        }

        private void Update()
        {
            HandleInteraction();
        }
        private void HandleInteraction()
        {
            // Raycast from the center of the viewport
            Ray ray = mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;
            
            Debug.DrawRay(ray.origin, ray.direction * interactRange, Color.red);

            if (Physics.Raycast(ray, out hit, interactRange, interactableLayer))
            {
                StackBlock block = hit.collider.GetComponentInParent<StackBlock>();
                
                if (block != null)
                {
                    Debug.Log($"[InteractionSystem] Hit: {hit.collider.name} | Found StackBlock on: {block.name}");
                    // New block hovered
                    if (currentHoveredBlock != block)
                    {
                        if (currentHoveredBlock != null) currentHoveredBlock.OnPointerExit(null);
                        currentHoveredBlock = block;
                        currentHoveredBlock.OnPointerEnter(null);
                    }

                    // Click to interact
                    if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        currentHoveredBlock.OnPointerClick(null);
                    }
                }
                else
                {
                    ClearHover();
                }
            }
            else
            {
                ClearHover();
            }
        }

        private void ClearHover()
        {
            if (currentHoveredBlock != null)
            {
                currentHoveredBlock.OnPointerExit(null);
                currentHoveredBlock = null;
            }
        }
    }
}
