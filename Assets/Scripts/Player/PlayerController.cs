using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] CharacterPhysics _physics;
        Input _inputs;

        void OnEnable()
        {
            if(_inputs == null)
                _inputs = new();
            _inputs.Inputs.Enable();
        }

        void OnDisable()
        {
            _inputs.Inputs.Disable();
        }

        // Update is called once per frame
        void Update()
        {
            _physics.TargetXVelocity = _inputs.Inputs.Directional.ReadValue<Vector2>().x * 5;

            if (_inputs.Inputs.Jump.triggered)
            {
                _physics.YVelocity = 10;
            }
        }
    }
}
