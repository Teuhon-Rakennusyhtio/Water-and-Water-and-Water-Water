using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WaWaWW
{
    public class StartButton : MonoBehaviour
    {

        public int gameStartScene;

        public void StartGame()
        {
            SceneManager.LoadScene(gameStartScene);

        }
    }
}
