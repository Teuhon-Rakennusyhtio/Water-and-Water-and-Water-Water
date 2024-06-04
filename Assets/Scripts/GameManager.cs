using Unity.VisualScripting;
using UnityEngine;

namespace WaWaWW
{
    public class GameManager : MonoBehaviour
    {
        static GameManager _instance;
        public static GameManager Instance 
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Instantiate(Resources.Load<GameObject>("Game Manager").GetComponent<GameManager>());
                }
                return _instance;
            }
        }
        [SerializeField] AudioManager _audioManager;
        public static AudioManager AudioManager { get {return Instance._audioManager; } }
        [SerializeField] DataWriter _dataWriter;
        public static DataWriter DataWriter { get { return Instance._dataWriter; } }

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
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
