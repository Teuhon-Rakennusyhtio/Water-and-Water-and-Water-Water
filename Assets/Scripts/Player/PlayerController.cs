using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] CharacterPhysics _physics;
        [SerializeField] WaterPhysics _waterPhysics;
        [SerializeField] Dasher _dasher;
        [SerializeField] Animator _animator;
        [SerializeField] Transform _spriteTransform;
        [SerializeField] float _speed = 5;
        [SerializeField] float _jumpHeight = 10;
        [Header("Particles")]
        [SerializeField] ParticleSystem _partJump;
        Input _inputs;
        float _grounded = 0f, _groundedCooldown = 0f;
        LayerMask _waterLayer;
        BoxCollider2D _collider;
        bool _inWater;

        void Start()
        {
            _waterLayer = LayerMask.GetMask("Water");
            _collider = GetComponent<BoxCollider2D>();
        }

        void OnEnable()
        {
            if (_inputs == null)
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
            bool isInWaterNow = Physics2D.OverlapBox(transform.position, _collider.bounds.size, 0, _waterLayer);
            bool waterEntered = isInWaterNow && !_inWater;
            bool waterExited = !isInWaterNow && _inWater;
            _inWater = isInWaterNow;


            if (_grounded > 0f)
            {
                _grounded -= Time.deltaTime;
            }
            if (_groundedCooldown > 0f)
            {
                _groundedCooldown -= Time.deltaTime;
            }
            if (_physics.IsGrounded && _groundedCooldown <= 0f)
            {
                _grounded = 0.2f;
            }


            Vector2 input = _inputs.Inputs.Directional.ReadValue<Vector2>();

            _dasher.enabled = !_inWater;
            _waterPhysics.enabled = _inWater;
            _physics.enabled = !_inWater;

            if (!_inWater)
            {
                _physics.TargetXVelocity = input.x * _speed;
                if (waterExited)
                    _physics.Velocity = _waterPhysics.Velocity;
            }
            else
            {
                _waterPhysics.TargetDirection = input;
                if (waterEntered)
                    _waterPhysics.Direction = _physics.Velocity.normalized;
            }


            if (Mathf.Abs(input.x) > 0.01f)
            {
                _spriteTransform.localScale = new(input.x > 0 ? 1 : -1, 1, 1);
            }

            if (_inputs.Inputs.Jump.triggered)
            {
                GameManager.Instance.AudioManager.PlayAudio(GSFX._JUMP, transform.position, pitch: UnityEngine.Random.Range(0.85f, 1.1f));
                if (_physics.IsGrounded)
                    _partJump.Play();
                _physics.YVelocity = _jumpHeight;
                _grounded = 0f;
                _groundedCooldown = 0.2f;
            }

            if (_inputs.Inputs.Dash.triggered && !_inWater)
            {
                GameManager.Instance.AudioManager.PlayAudio(GSFX._DASH_1, transform.position, pitch: UnityEngine.Random.Range(0.85f, 1.1f));
                _dasher.Dash();
            }



            HandleAnimations();
        }

        void HandleAnimations()
        {
            Vector2 input = _inputs.Inputs.Directional.ReadValue<Vector2>();
            _animator.SetBool("IsGrounded", _grounded > 0f);
            _animator.SetFloat("UpDown", _physics.YVelocity);
            _animator.SetBool("IsMoving", Mathf.Abs(input.x) > 0.01f);
            float speedMagnitude = Mathf.Abs(_physics.XVelocity) / _speed;
            float speed = (input.x > 0f && _physics.XVelocity > 0f) || (input.x < 0f && _physics.XVelocity < 0f) ? Mathf.Max(0.1f, speedMagnitude) : 0.1f;
            _animator.SetFloat("MoveSpeed", speed);
        }
    }
}
