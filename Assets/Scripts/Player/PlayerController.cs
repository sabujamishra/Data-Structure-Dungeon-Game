using UnityEngine;
using UnityEngine.InputSystem;

namespace DataStructureDungeon.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSmoothing = 10f;
        
        private CharacterController controller;
        private Transform cam;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            cam = Camera.main.transform;
        }

        private void Update()
        {
            HandleMovement();
        }

        private void HandleMovement()
        {
            if (Core.GameManager.Instance != null && Core.GameManager.Instance.CurrentState != Core.GameManager.GameState.Playing)
            {
                return; // Only move when playing
            }

            float horizontal = 0f;
            float vertical = 0f;

            if (Keyboard.current != null)
            {
                horizontal = (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed ? 1f : 0f) - 
                             (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed ? 1f : 0f);
                
                vertical = (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed ? 1f : 0f) - 
                           (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed ? 1f : 0f);
            }

            // 1. Force player to always face the same horizontal direction as the camera
            Vector3 camEuler = cam.eulerAngles;
            transform.rotation = Quaternion.Euler(0, camEuler.y, 0);

            // 2. Calculate direction relative to camera (Strafe movement)
            Vector3 camForward = cam.forward;
            Vector3 camRight = cam.right;
            camForward.y = 0;
            camRight.y = 0;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 direction = (camForward * vertical + camRight * horizontal).normalized;

            if (direction.magnitude >= 0.1f)
            {
                controller.Move(direction * moveSpeed * Time.deltaTime);
            }
        }
    }
}
