using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class WaterPhysics : MonoBehaviour
    {
        public Vector2 TargetDirection;
        public Vector2 Direction { get { return _direction; } set { _direction = value.normalized; } }
        public Vector2 Velocity { get { return _direction * _swimSpeed; } }
        [SerializeField] float _turnSpeed = 200;
        [SerializeField] float _swimSpeed = 10;
        Vector2 _direction;
        LayerMask _groundLayer;
        BoxCollider2D _collider;
        bool _wasHit = false;
        // Start is called before the first frame update
        void Start()
        {
            _collider = GetComponent<BoxCollider2D>();
            _groundLayer = LayerMask.GetMask("Ground");
        }

        // Update is called once per frame
        void Update()
        {
            CalculateDirection();
            //Vector2 angleVector = Matrix4x4.Rotate(Quaternion.Euler(0, 0, Time.time * 20)).MultiplyVector(Vector3.up).normalized;
            Debug.DrawRay(transform.position, _direction, Color.magenta);

            RaycastHit2D hit = Physics2D.BoxCast(transform.position + Vector3.one * 0.01f, _collider.bounds.size, 0, (Vector3)_direction, Time.deltaTime * _swimSpeed, _groundLayer);
            
            if (!_wasHit && hit)
            {
                _direction = Vector2.Reflect(_direction, hit.normal);
            }
            else if (_wasHit && hit)
            {
                while (Physics2D.OverlapBox(transform.position, _collider.bounds.size, 0, _groundLayer))
                    transform.position += (Vector3)_direction * 0.005f;
                
                //_direction * -1;
            }
            _wasHit = hit;
            Debug.Log((bool)hit);

            transform.position += (Vector3)_direction * Time.deltaTime * _swimSpeed;
        }

        void CalculateDirection()
        {
            if (TargetDirection == Vector2.zero) return;
            float currentAngle = Vector2.SignedAngle(Vector2.up, _direction);
            float targetAngle = Vector2.SignedAngle(Vector2.up, TargetDirection);
            //float angleDifference = Mathf.Abs(currentAngle - targetAngle) / 100;
            float angleDifference = (180 - Mathf.Abs(Mathf.Abs(currentAngle - targetAngle) - 180)) / 100; 
            //Debug.Log(angleDifference);
            currentAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, Time.deltaTime * _turnSpeed * angleDifference);
            _direction = Matrix4x4.Rotate(Quaternion.Euler(0, 0, currentAngle)).MultiplyVector(Vector3.up).normalized;
        }
    }
}
