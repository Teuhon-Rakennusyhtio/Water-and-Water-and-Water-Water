using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class Dasher : MonoBehaviour
    {
        [SerializeField] Transform _indicatorBase, _indicatorPointer;
        [SerializeField] CharacterPhysics _physics;
        [SerializeField] float _dashMagnitude = 1;
        [SerializeField] ParticleSystem _partDash;
        LayerMask _dashableLayer;
        LayerMask _groundLayer;
        CircleCollider2D _dashRadius;
        Vector2 _dashDirection;
        Vector2 _dashPosition;
        bool _canDash;
        public bool DashFinished { private set; get; }
        public bool CanDash { get { return _canDash; } }
        public Vector2 DashDirection { get { return _dashDirection; } }

        // Start is called before the first frame update
        void Start()
        {
            DashFinished = true;
            _dashableLayer = LayerMask.GetMask("Dashable", "Water");
            _groundLayer = LayerMask.GetMask("Ground");
            _dashRadius = GetComponent<CircleCollider2D>();
        }

        public void Dash()
        {
            if (!_canDash) return;
            DashFinished = false;
            _physics.enabled = false;
            //_physics.XVelocity = _dashDirection.x * _dashMagnitude;
            //_physics.YVelocity = _dashDirection.y * _dashMagnitude;
            float angle = Vector2.SignedAngle(Vector2.up, _dashDirection);
            GameManager.AudioManager.PlayAudio(GSFX._DASH_1, transform.position, pitch: Random.Range(0.85f, 1.1f));
            _partDash.transform.localEulerAngles = new Vector3(0, 0, angle);
            _partDash.Play();
            StartCoroutine(IEDash());
        }

        IEnumerator IEDash()
        {
            while (Vector2.Dot((_dashPosition - (Vector2)transform.position).normalized, _dashDirection) > 0f)
            {
                transform.parent.position += (Vector3)_dashDirection * _dashMagnitude * Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
            _physics.enabled = true;
            _physics.Velocity = _dashDirection * _dashMagnitude;
            DashFinished = true;
        }

        void OnDisable()
        {
            StopAllCoroutines();
            DashFinished = true;
            _indicatorBase.localScale = Vector3.zero;
        }

        // Update is called once per frame
        void Update()
        {
            Collider2D[] dashables = Physics2D.OverlapCircleAll(transform.position, _dashRadius.radius, _dashableLayer);
            if (dashables.Length > 0 && DashFinished)
            {
                _canDash = true;
                _indicatorBase.localScale = Vector3.one;
                Vector2 usedDashable = Vector2.zero;
                float distance = 999;
                foreach (var dashable in dashables)
                {
                    Vector2 closestPoint = dashable.ClosestPoint(transform.position);
                    int iterations = 1024;
                    bool isValid = true;

                    if (Vector2.Dot(_physics.Velocity.normalized, (closestPoint - (Vector2)transform.position).normalized) < -0.4f && _physics.Velocity != Vector2.zero)
                    {
                        isValid = false;
                    }

                    if (Physics2D.OverlapCircle(closestPoint, 1, _groundLayer) && isValid)
                    for (int i = 0; i < iterations; i++)
                    {
                        float magnitude = (1 + i - (i % 4)) * 0.0025f;
                        Vector2 direction = (i % 4) switch
                        {
                            0 => Vector2.up,
                            1 => Vector2.right,
                            2 => Vector2.left,
                            _ => Vector2.down
                        };

                        Vector2 potentialPoint = closestPoint + direction * magnitude;

                        Vector2 potentialDirection = potentialPoint - (Vector2)transform.position;

                        //Debug.DrawRay(potentialPoint, Vector2.up * 0.5f, Color.red);
                        //Debug.DrawRay(potentialPoint, Vector2.down * 0.5f, Color.red);
                        //Debug.DrawRay(potentialPoint, Vector2.left * 0.5f, Color.red);
                        //Debug.DrawRay(potentialPoint, Vector2.right * 0.5f, Color.red);
                        //Debug.LogError($"Conditions: not inside ground: {!Physics2D.OverlapCircle(potentialPoint, 1, _groundLayer)}, inside dashable: {(bool)Physics2D.OverlapCircle(potentialPoint, 1, _dashableLayer)}");

                        if (!Physics2D.OverlapCircle(potentialPoint, 0.7f, _groundLayer) &&
                            Physics2D.OverlapCircle(potentialPoint, 0.1f, _dashableLayer) &&
                            Vector2.Distance(potentialPoint, transform.position) <= _dashRadius.radius &&
                            !Physics2D.CircleCast(transform.position, 0.35f, potentialDirection.normalized, potentialDirection.magnitude, _groundLayer))
                        {
                            closestPoint += direction * magnitude;
                            i = iterations;
                        }

                        if (i == iterations - 1)
                        {
                            isValid = false;
                            //_canDash = false;
                        }
                    }

                    float pointDistance = Vector2.Distance(closestPoint, transform.position);
                    if (pointDistance < distance && isValid)
                    {
                        distance = pointDistance;
                        usedDashable = closestPoint;
                    }
                }

                if (usedDashable != Vector2.zero)
                {
                    _indicatorBase.localPosition = usedDashable;
                    _dashDirection = (usedDashable - (Vector2)transform.position).normalized;
                    _dashPosition = usedDashable;
                    float angle = Vector2.SignedAngle(Vector2.up, _dashDirection);
                    _indicatorPointer.localEulerAngles = new Vector3(0, 0, angle);
                }
                else
                {
                    _canDash = false;
                    _indicatorBase.localScale = Vector3.zero;
                }
                
            }
            else
            {
                _canDash = false;
                _indicatorBase.localScale = Vector3.zero;
            }
        }
    }
}
