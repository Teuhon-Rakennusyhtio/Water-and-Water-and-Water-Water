using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public abstract class PlayerState
    {
        protected PlayerController _playerController;
        public PlayerState(PlayerController controller)
        {
            _playerController = controller;
        }

        public abstract void Update();
    }
}
