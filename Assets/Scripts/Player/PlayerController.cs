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
        [SerializeField] SpriteRenderer _renderer;
        [SerializeField] float _speed = 5;
        [SerializeField] float _jumpHeight = 10;
        [Header("Particles")]
        [SerializeField] ParticleSystem _partJump;
        Input _inputs;
        float _grounded = 0f, _groundedCooldown = 0f;
        LayerMask _waterLayer, _levelExit;
        BoxCollider2D _collider;
        bool _inWater;

        void Start()
        {
            _waterLayer = LayerMask.GetMask("Water");
            _levelExit = LayerMask.GetMask("LevelExit");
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
            bool isInWaterNow = Physics2D.OverlapBox(transform.position, _collider.bounds.size * 0.5f, 0, _waterLayer);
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

            if (Physics2D.OverlapBox(_collider.transform.position, _collider.bounds.size, 0, _levelExit))
            {
                Collider2D levelExit = Physics2D.OverlapBox(_collider.transform.position, _collider.bounds.size, 0, _levelExit);
                levelExit.GetComponent<LevelExit>().EnableTimerPrompt();

            }


            Vector2 input = _inputs.Inputs.Directional.ReadValue<Vector2>();

            _dasher.enabled = !_inWater;
            _waterPhysics.enabled = _inWater;
            _physics.enabled = !_inWater;

            if (!_inWater)
            {
                _spriteTransform.rotation = Quaternion.Euler(0, 0, Mathf.MoveTowardsAngle(_spriteTransform.eulerAngles.z, 0, Time.deltaTime * 200));
                _physics.TargetXVelocity = input.x * _speed;
                if (waterExited)
                {
                    GameManager.AudioManager.GoOutOfWater();
                    _physics.Velocity = _waterPhysics.Velocity;
                }
            }
            else
            {
                _spriteTransform.rotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.right, _waterPhysics.Direction));
                _waterPhysics.TargetDirection = input;
                if (waterEntered)
                {
                    GameManager.AudioManager.GoUnderWater();
                    _waterPhysics.Direction = _physics.Velocity.normalized;
                    _waterPhysics.TemporarySpeed = _physics.Velocity.magnitude;
                }
            }

            if (waterExited)
            {
                _renderer.flipX = _physics.XVelocity < 0f;
                _renderer.flipY = false;
                if (_physics.XVelocity < 0f)
                {
                    _spriteTransform.rotation = Quaternion.Euler(0, 0, _spriteTransform.eulerAngles.z + 180);
                }
            }
            else if (Mathf.Abs(input.x) > 0.01f && !_inWater)
            {
                _renderer.flipX = input.x < 0f;
            }
            else if (_inWater)
            {
                _renderer.flipY = _waterPhysics.Direction.x < 0.04f;
                _renderer.flipX = false;
            }

            if (_inputs.Inputs.Jump.triggered)
            {
                if (_physics.IsGrounded)
                {
                    GameManager.AudioManager.PlayAudio(GSFX._JUMP, transform.position, pitch: UnityEngine.Random.Range(0.85f, 1.1f));
                    _partJump.Play();
                    _physics.YVelocity = _jumpHeight;
                    _grounded = 0f;
                    _groundedCooldown = 0.2f;
                }
            }

            if (_inputs.Inputs.Dash.triggered && !_inWater)
            {
                _dasher.Dash();
            }
            else if (_inputs.Inputs.Dash.triggered && _inWater)
            {
                _waterPhysics.TemporarySpeed = 20;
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
