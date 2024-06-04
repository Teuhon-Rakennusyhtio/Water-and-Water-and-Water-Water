using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class UIController : MonoBehaviour
    {
        void Awake()
        {
            ToggleVisibility(false);
        }
        public void ToggleVisibility(bool isActive)
        {
            gameObject.SetActive(isActive);
        }
    }
}
