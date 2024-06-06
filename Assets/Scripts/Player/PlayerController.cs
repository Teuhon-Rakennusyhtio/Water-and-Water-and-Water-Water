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
        [SerializeField] Trail _trail;
        [SerializeField] float _speed = 5;
        [SerializeField] float _jumpHeight = 10;
        [Header("Particles")]
        [SerializeField] ParticleSystem _partJump;
        Input _inputs;
        float _grounded = 0f, _groundedCooldown = 0f;
        LayerMask _waterLayer, _levelExit;
        BoxCollider2D _collider;
        
        public PlayerState CurrentState;
        public CharacterPhysics GroundPhysics { get { return _physics; } }
        public WaterPhysics WaterPhysics { get { return _waterPhysics; } }
        public Dasher Dasher { get { return _dasher; } }
        public Animator Animator { get { return _animator; } }
        public Transform SpriteTransform { get { return _spriteTransform; } }
        public SpriteRenderer SpriteRenderer { get { return _renderer; } }
        public ParticleSystem JumpParticle { get { return _partJump; } }
        public BoxCollider2D Collider { get { return _collider; } }
        public Trail Trail { get { return _trail; } }
        public float JumpHeight { get { return _jumpHeight; } }
        public float Speed { get { return _speed; } }
        public Vector2 MoveInput { private set; get; }
        public bool JumpInput { private set; get; }
        public bool DashInput { private set; get; }
        public bool InWater { private set; get; }
        public bool IsFrozen { private set; get; } = false;
        public bool Grounded
        {
            get
            {
                return _grounded > 0f;
            }
            set
            {
                if (value)
                {
                    _grounded = 0.2f;
                    _groundedCooldown = 0f;
                }
                else
                {
                    _grounded = 0f;
                    _groundedCooldown = 0.1f;
                }
            }
        }

        void Start()
        {
            _waterLayer = LayerMask.GetMask("Water");
            _levelExit = LayerMask.GetMask("LevelExit");
            _collider = GetComponent<BoxCollider2D>();
            CurrentState = new PlayerGroundedState(this);
            CurrentState.Start();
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
            InWater = Physics2D.OverlapBox(transform.position, _collider.bounds.size * 0.5f, 0, _waterLayer);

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
                levelExit.GetComponent<LevelExit>().EnableExitPrompt();
                _collider.transform.position = levelExit.transform.position;
                IsFrozen = true;
            }


            MoveInput = _inputs.Inputs.Directional.ReadValue<Vector2>();
            JumpInput = _inputs.Inputs.Jump.triggered;
            DashInput = _inputs.Inputs.Dash.triggered;

            CurrentState.Update();
        }
    }
}
