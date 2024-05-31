using Unity.VisualScripting;
using UnityEngine;

namespace WaWaWW
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        [SerializeField] public AudioManager AudioManager;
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

        void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.P))
                AudioManager.PlayMusic(GMusic._MUSIC_CLIP);
            if (UnityEngine.Input.GetKeyDown(KeyCode.O))
                AudioManager.PlayMusic(GMusic._MUSIC_CLIP_2);
        }

    }
}
