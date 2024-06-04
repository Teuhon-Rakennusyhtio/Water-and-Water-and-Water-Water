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
        [SerializeField] Timer _timer;

        public void EnableTimerPrompt()
        {
            _uiController.ToggleVisibility(true);
            _timer.IsPaused(true);
            Debug.Log(_timer.Time);
        }
        public void SubmitPlayerData()
        {
            GameData dataToSubmit = new GameData(_timer.Time, _uiController.ReturnPlayerName(), 0);
            Debug.Log(dataToSubmit);
            GameManager.DataWriter.WriteToFile(dataToSubmit);
        }
        public void ChangeToLevel(string levelName)
        {
            SceneManager.LoadScene(levelName);
        }
        public void ReturnToTitle()
        {
            SceneManager.LoadScene(titleStr);
        }
    }
}