using UnityEngine;

namespace DataStructureDungeon.Core
{
    public class MobilePerformanceManager : MonoBehaviour
    {
        [Header("Optimization Settings")]
        [SerializeField] private int targetFrameRate = 60;
        [SerializeField] private bool disableSleepTimeout = true;
        
        private void Awake()
        {
            // 1. Disable V-Sync (Required to control targetFrameRate manually)
            QualitySettings.vSyncCount = 0;

            // 2. Set Target Frame Rate for Mobile
            Application.targetFrameRate = targetFrameRate;
            
            // 3. Prevent screen dimming during gameplay
            if (disableSleepTimeout)
            {
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
            }

            Debug.Log($"[PerformanceManager] Production Guardrails Set: {targetFrameRate} FPS | V-Sync Off | Sleep Timeout Disabled.");
        }

        // Potential for more guardrails (e.g., dynamically adjusting quality if FPS drops)
    }
}
