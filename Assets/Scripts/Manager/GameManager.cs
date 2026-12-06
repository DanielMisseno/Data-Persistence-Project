using UnityEngine;

namespace Manager
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        
        public string PlayerName { get; private set; }

        public void OnPlayerNameInputChanged(string newName)
        {
            PlayerName = newName;
        }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            PlayerName = string.Empty;
            DontDestroyOnLoad(gameObject);
        }
    }
}
