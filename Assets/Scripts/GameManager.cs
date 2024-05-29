using UnityEngine;

namespace WaWaWW
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        public static float gameTime;
        [SerializeField] DataWriter _dataWriter;
        [SerializeField] Timer _timer;
        public static DataWriter DataWriter { get { return Instance._dataWriter; } }

        void Awake()
        {
            if (Instance != null)
                throw new System.ApplicationException("There can ever be only one GameManager! Something is very wrong...");
            Instance = this;
            DontDestroyOnLoad(gameObject);
            _dataWriter.WriteToFile(9999f, "Jonne3V", 0);
            _dataWriter.PrintFile();
        }

        void FixedUpdate()
        {
            gameTime = _timer.Time;
        }
    }
}
