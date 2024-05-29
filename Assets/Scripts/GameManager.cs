using UnityEngine;

namespace WaWaWW
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        [SerializeField] DataWriter _dataWriter;
        public static DataWriter DataWriter { get { return Instance._dataWriter; } }

        void Awake()
        {
            if (Instance != null)
                throw new System.ApplicationException("There can ever be only one GameManager! Something is very wrong...");
            Instance = this;
            DontDestroyOnLoad(gameObject);
            _dataWriter.WriteToFile(new GameData(1f, "What am I doing", 1));
            _dataWriter.PrintFile();
        }

    }
}
