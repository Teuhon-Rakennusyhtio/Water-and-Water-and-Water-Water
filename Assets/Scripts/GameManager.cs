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
            
        }

    }
}
