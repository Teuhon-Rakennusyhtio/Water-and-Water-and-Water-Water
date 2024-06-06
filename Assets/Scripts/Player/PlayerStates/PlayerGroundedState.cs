using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class PlayerGroundedState : PlayerState
    {
        public PlayerGroundedState(PlayerController controller) : base(controller)
        {

        }

        public override void Exit()
        {
            
        }

        public override void Start()
        {
            PlayerController.WaterPhysics.enabled = false;
            PlayerController.GroundPhysics.enabled = true;
            PlayerController.Grounded = false;
        }

        public override void Update()
        {
            PlayerController.SpriteTransform.rotation = Quaternion.Euler(0, 0, Mathf.MoveTowardsAngle(PlayerController.SpriteTransform.eulerAngles.z, 0, Time.deltaTime * 200));
            PlayerController.GroundPhysics.TargetXVelocity = PlayerController.MoveInput.x * PlayerController.Speed;

            if (Mathf.Abs(PlayerController.MoveInput.x) > 0.01f)
            {
                PlayerController.SpriteRenderer.flipX = PlayerController.MoveInput.x < 0f;
            }

            if (PlayerController.Grounded)
            {
                PlayerController.Trail.TrailEnabled = false;
            }

            if (PlayerController.JumpInput && PlayerController.Grounded)
            {
                GameManager.AudioManager.PlayAudio(GSFX._JUMP, PlayerController.transform.position, pitch: Random.Range(0.85f, 1.1f));
                PlayerController.JumpParticle.Play();
                PlayerController.GroundPhysics.YVelocity = PlayerController.JumpHeight;
                PlayerController.Grounded = false;
            }

            if (PlayerController.DashInput && PlayerController.Dasher.CanDash)
            {
                ChangeState(new PlayerDashingState(PlayerController));
            }

            if (PlayerController.InWater)
            {
                ChangeState(new PlayerInWaterState(PlayerController));
            }

            HandleAnimations();
        }

        void HandleAnimations()
        {
            PlayerController.Animator.SetBool("IsGrounded", PlayerController.Grounded);
            PlayerController.Animator.SetFloat("UpDown", PlayerController.GroundPhysics.YVelocity);
            PlayerController.Animator.SetBool("IsMoving", Mathf.Abs(PlayerController.MoveInput.x) > 0.01f);
            float speedMagnitude = Mathf.Abs(PlayerController.GroundPhysics.XVelocity) / PlayerController.Speed;
            float speed = (PlayerController.MoveInput.x > 0f && PlayerController.GroundPhysics.XVelocity > 0f) || (PlayerController.MoveInput.x < 0f && PlayerController.GroundPhysics.XVelocity < 0f) ? Mathf.Max(0.1f, speedMagnitude) : 0.1f;
            PlayerController.Animator.SetFloat("MoveSpeed", speed);
        }
    }
}
