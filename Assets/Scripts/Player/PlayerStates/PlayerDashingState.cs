using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class PlayerDashingState : PlayerState
    {
        public PlayerDashingState(PlayerController controller) : base(controller)
        {

        }

        public override void Exit()
        {
            PlayerController.Animator.SetBool("IsDashing", false);
            //PlayerController.Trail.TrailEnabled = false;
            PlayerController.SpriteRenderer.flipX = PlayerController.GroundPhysics.XVelocity < 0f;
            PlayerController.SpriteRenderer.flipY = false;
            if (PlayerController.GroundPhysics.XVelocity < 0f)
            {
                PlayerController.SpriteTransform.rotation = Quaternion.Euler(0, 0, PlayerController.SpriteTransform.eulerAngles.z + 180);
            }
        }

        public override void Start()
        {
           
            PlayerController.Animator.Play("P_dash");
            PlayerController.Animator.SetBool("IsDashing", true);
            PlayerController.Dasher.Dash();
            PlayerController.SpriteTransform.rotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.right, PlayerController.Dasher.DashDirection));
            PlayerController.SpriteRenderer.flipY = PlayerController.Dasher.DashDirection.x < 0.04f;
            PlayerController.SpriteRenderer.flipX = false;
            PlayerController.Trail.TrailEnabled = true;
        }

        public override void Update()
        {
            if (PlayerController.Dasher.DashFinished)
            {
                if (!PlayerController.InWater)
                    ChangeState(new PlayerGroundedState(PlayerController));
                else
                    ChangeState(new PlayerInWaterState(PlayerController));
            }
        }
    }
}
