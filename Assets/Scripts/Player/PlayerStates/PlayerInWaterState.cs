using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class PlayerInWaterState : PlayerState
    {
        public PlayerInWaterState(PlayerController controller) : base(controller)
        {

        }

        public override void Exit()
        {
            PlayerController.Animator.SetBool("IsSwimming", false);
            PlayerController.GroundPhysics.enabled = true;
            PlayerController.GroundPhysics.Velocity = PlayerController.WaterPhysics.Velocity;
            PlayerController.WaterPhysics.enabled = false;
            PlayerController.Dasher.enabled = true;

            PlayerController.SpriteRenderer.flipX = PlayerController.GroundPhysics.XVelocity < 0f;
            PlayerController.SpriteRenderer.flipY = false;
            if (PlayerController.GroundPhysics.XVelocity < 0f)
            {
                PlayerController.SpriteTransform.rotation = Quaternion.Euler(0, 0, PlayerController.SpriteTransform.eulerAngles.z + 180);
            }
            GameManager.AudioManager.GoOutOfWater();
        }

        public override void Start()
        {
            PlayerController.Animator.SetBool("IsSwimming", true);
            PlayerController.Dasher.enabled = false;
            PlayerController.WaterPhysics.enabled = true;
            PlayerController.WaterPhysics.Direction = PlayerController.GroundPhysics.Velocity.normalized;
            PlayerController.WaterPhysics.TemporarySpeed = PlayerController.GroundPhysics.Velocity.magnitude;
            PlayerController.GroundPhysics.enabled = false;
            GameManager.AudioManager.GoUnderWater();
        }

        public override void Update()
        {
            PlayerController.SpriteTransform.rotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.right, PlayerController.WaterPhysics.Direction));
            PlayerController.SpriteRenderer.flipY = PlayerController.WaterPhysics.Direction.x < 0.04f;
            PlayerController.SpriteRenderer.flipX = false;
            PlayerController.WaterPhysics.TargetDirection = PlayerController.MoveInput;

            if (PlayerController.DashInput)
            {
                PlayerController.WaterPhysics.TemporarySpeed = 20;
                GameManager.AudioManager.PlayAudio(GSFX._DASH_1, PlayerController.transform.position);
            }

            PlayerController.Trail.TrailEnabled = PlayerController.WaterPhysics.TemporarySpeed > PlayerController.WaterPhysics.TargetSpeed;

            if (!PlayerController.InWater)
            {
                ChangeState(new PlayerGroundedState(PlayerController));
            }
        }
    }
}
