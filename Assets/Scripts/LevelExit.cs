using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace WaWaWW
{
    public class LevelExit : MonoBehaviour
    {
        private string titleStr = "TitleScreen";
        [SerializeField] UIController _uiController;

        public void FinishLevel()
        {
            _uiController.ToggleVisibility(true);
            Timer timer = FindAnyObjectByType<Timer>();
            Debug.Log(timer.Time);
            // SceneManager.LoadScene(titleStr);
        }
    }
}
