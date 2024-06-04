using TMPro;
using UnityEngine;
using UnityEngine.Scripting;

namespace WaWaWW
{
    public class Timer : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI _textMeshPro;
        public float Time { get; set; }
        bool paused = false;
        void Update()
        {
            if (!paused)
                Time += UnityEngine.Time.deltaTime;
            if (UnityEngine.Input.GetKeyDown(KeyCode.R))
                Reset();
            if (UnityEngine.Input.GetKeyDown(KeyCode.P))
                IsPaused(true);
        }
        void FixedUpdate()
        {
            _textMeshPro.text = "Time: " + (int)Time;
        }
        public void IsPaused(bool state)
        {
            paused = state;
        }
        public void Reset()
        {
            Time = 0;
        }
    }
}
