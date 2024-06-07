using UnityEngine;
using UnityEngine.SceneManagement;

namespace WaWaWW
{
    public class GoToScene : MonoBehaviour
    {
        public void OpenScene(string scene)
        {
            SceneManager.LoadScene(scene);
        }
    }
}
