using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class WaterPhysics : MonoBehaviour
    {
        public Vector2 TargetDirection;
        public Vector2 Direction { get { return _direction; } set { _direction = value.normalized; } }
        public Vector2 Velocity { get { return _direction * TemporarySpeed; } }
        public float TemporarySpeed;
        public float TargetSpeed { get { return _swimSpeed; } }
        [SerializeField] float _turnSpeed = 200;
        [SerializeField] float _swimSpeed = 10;
        Vector2 _direction;
        LayerMask _groundLayer;
        BoxCollider2D _collider;
        bool _wasHit = false;
        // Start is called before the first frame update
        void Start()
        {
            TemporarySpeed = _swimSpeed;
            _collider = GetComponent<BoxCollider2D>();
            _groundLayer = LayerMask.GetMask("Ground");
        }

        // Update is called once per frame
        void Update()
        {
            CalculateSpeed();
            CalculateDirection();
            //Vector2 angleVector = Matrix4x4.Rotate(Quaternion.Euler(0, 0, Time.time * 20)).MultiplyVector(Vector3.up).normalized;
            Debug.DrawRay(transform.position, _direction, Color.magenta);

            RaycastHit2D hit = Physics2D.BoxCast(transform.position + Vector3.one * 0.01f, _collider.bounds.size, 0, (Vector3)_direction, Time.deltaTime * TemporarySpeed, _groundLayer);
            
            if (!_wasHit && hit)
            {
                float angle = Vector2.SignedAngle(Vector2.Perpendicular(hit.normal), _direction);
                if (angle > 90f) angle = 180f - angle;
                //Debug.Log(angle);
                _direction = Vector2.Reflect(_direction, hit.normal);
                TemporarySpeed -= TemporarySpeed / 2 * Mathf.InverseLerp(0, 90, angle);
            }
            else if (_wasHit && hit)
            {
                while (Physics2D.OverlapBox(transform.position, _collider.bounds.size, 0, _groundLayer))
                    transform.position -= (Vector3)_direction * 0.005f;
            }
            _wasHit = hit;

            transform.position += (Vector3)_direction * Time.deltaTime * TemporarySpeed;
        }

        void CalculateSpeed()
        {
            TemporarySpeed = Mathf.MoveTowards(TemporarySpeed, _swimSpeed, Time.deltaTime * 10);
        }

        void CalculateDirection()
        {
            if (TargetDirection == Vector2.zero) return;
            float currentAngle = Vector2.SignedAngle(Vector2.up, _direction);
            float targetAngle = Vector2.SignedAngle(Vector2.up, TargetDirection);
            float angleDifference = (180 - Mathf.Abs(Mathf.Abs(currentAngle - targetAngle) - 180)) / 100;
            currentAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, Time.deltaTime * _turnSpeed * angleDifference);
            _direction = Matrix4x4.Rotate(Quaternion.Euler(0, 0, currentAngle)).MultiplyVector(Vector3.up).normalized;
        }
    }
}
