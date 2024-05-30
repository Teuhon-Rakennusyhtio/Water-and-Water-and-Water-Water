using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class QuitButton : MonoBehaviour
    {
        
        public void QuitGame()
        {
            Application.Quit();
            Debug.Log("Voi pojat poistusit pelistä ny!");
            //making sure the button works

        }

    }
}
