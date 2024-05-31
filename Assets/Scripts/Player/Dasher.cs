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
        bool _canDash;
        // Start is called before the first frame update
        void Start()
        {
            _dashableLayer = LayerMask.GetMask("Dashable", "Water");
            _groundLayer = LayerMask.GetMask("Ground");
            _dashRadius = GetComponent<CircleCollider2D>();
        }

        public void Dash()
        {
            if (!_canDash) return;
            _physics.XVelocity = _dashDirection.x * _dashMagnitude;
            _physics.YVelocity = _dashDirection.y * _dashMagnitude;
            float angle = Vector2.SignedAngle(Vector2.up, _dashDirection);
            _partDash.transform.localEulerAngles = new Vector3(0, 0, angle);
            _partDash.Play();
        }

        void OnDisable()
        {
            _indicatorBase.localScale = Vector3.zero;
        }

        // Update is called once per frame
        void Update()
        {
            Collider2D[] dashables = Physics2D.OverlapCircleAll(transform.position, _dashRadius.radius, _dashableLayer);
            if (dashables.Length > 0)
            {
                _canDash = true;
                _indicatorBase.localScale = Vector3.one;
                Vector2 usedDashable = Vector2.zero;
                float distance = 999;
                foreach (var dashable in dashables)
                {
                    Vector2 closestPoint = dashable.ClosestPoint(transform.position);
                    int iterations = 32;
                    bool isValid = true;
                    for (int i = 0; i < iterations; i++)
                    {
                        float magnitude = 1 + i - (i % 4);
                        Vector2 direction = (i % 4) switch
                        {
                            0 => Vector2.up,
                            1 => Vector2.left,
                            3 => Vector2.right,
                            _ => Vector2.down
                        };

                        if (!Physics2D.OverlapCircle(closestPoint + direction * magnitude, 1, _groundLayer))
                        {
                            closestPoint += direction * magnitude;
                        }

                        if (i == iterations - 1)
                        {
                            isValid = false;
                        }
                    }

                    float pointDistance = Vector2.Distance(closestPoint, transform.position);
                    if (pointDistance < distance && isValid)
                    {
                        distance = pointDistance;
                        usedDashable = closestPoint;
                    }
                }
                _indicatorBase.localPosition = usedDashable;
                _dashDirection = (usedDashable - (Vector2)transform.position).normalized;
                float angle = Vector2.SignedAngle(Vector2.up, _dashDirection);
                _indicatorPointer.localEulerAngles = new Vector3(0, 0, angle);
                
            }
            else
            {
                _canDash = false;
                _indicatorBase.localScale = Vector3.zero;
            }
        }
    }
}
