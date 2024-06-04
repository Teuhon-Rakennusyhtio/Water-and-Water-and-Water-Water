using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WaWaWW
{
    public class LevelExit : MonoBehaviour
    {
        private string titleStr = "TitleScreen";

        public void FinishLevel()
        {
            Timer timer = FindAnyObjectByType<Timer>();
            Debug.Log(timer.Time);
            SceneManager.LoadScene(titleStr);
        }
    }
}
