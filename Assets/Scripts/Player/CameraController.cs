using UnityEngine;
using UnityEngine.InputSystem;

namespace DataStructureDungeon.Player
{
    public class CameraController : MonoBehaviour
    {
        [Header("Target Settings")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0, 2f, -5f);
        
        [Header("Rotation Settings")]
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float verticalMinLimit = -20f;
        [SerializeField] private float verticalMaxLimit = 80f;

        private float rotationX = 0f;
        private float rotationY = 0f;

        private void Start()
        {
            if (target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) target = player.transform;
            }

            // Cursor visibility is now managed by GameManager based on GameState

            // Initial rotation based on current camera transform
            Vector3 angles = transform.eulerAngles;
            rotationX = angles.y;
            rotationY = angles.x;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            // Handle Mouse Input
            if (Mouse.current != null)
            {
                Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity * 0.1f;
                rotationX += mouseDelta.x;
                rotationY -= mouseDelta.y;
                rotationY = Mathf.Clamp(rotationY, verticalMinLimit, verticalMaxLimit);
            }

            // Calculate Rotation and Position
            Quaternion rotation = Quaternion.Euler(rotationY, rotationX, 0);
            Vector3 position = target.position + rotation * offset;

            transform.rotation = rotation;
            transform.position = position;
        }

        public float GetTargetYRotation()
        {
            return rotationX;
        }
    }
}
