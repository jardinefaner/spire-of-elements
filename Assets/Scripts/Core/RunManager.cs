using UnityEngine;

namespace SpireOfElements.Core
{
    public class RunManager : MonoBehaviour
    {
        public static RunManager Instance { get; private set; }

        public int CurrentFloor { get; private set; }
        public int MaxFloors => 10;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void InitRun()
        {
            CurrentFloor = 1;
        }

        public void AdvanceFloor()
        {
            CurrentFloor++;
            if (CurrentFloor > MaxFloors)
            {
                // Trigger boss fight
                UnityEngine.SceneManagement.SceneManager.LoadScene("Boss");
            }
            else if (CurrentFloor % 3 == 0)
            {
                // Blessing pick every 3 floors
                UnityEngine.SceneManagement.SceneManager.LoadScene("BlessingPick");
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("Combat");
            }
        }
    }
}
