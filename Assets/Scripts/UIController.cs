using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace WaWaWW
{
    public class UIController : MonoBehaviour
    {
        [SerializeField] TMP_InputField _tMP_InputField;
        void Awake()
        {
            ToggleVisibility(false);
        }
        public void ToggleVisibility(bool isActive)
        {
            gameObject.SetActive(isActive);
        }
        public string ReturnPlayerName()
        {
            return _tMP_InputField.text;
        }
    }
}