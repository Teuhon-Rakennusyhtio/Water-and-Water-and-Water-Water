using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace WaWaWW
{
    [RequireComponent(typeof(Collider2D))]
    public class CharacterPhysics : MonoBehaviour
    {
        public float TerminalVelocity = -9;
        public float YAcceleration = 15;
        public float XAcceleration = 10;
        public float XDeceleration = 10;
        public float TargetXVelocity = 0;
        public float TurnSpeed = 1;
        public float YVelocity { get { return _velocity.y; } set { _velocity.Set(_velocity.x, value); } }
        public float XVelocity { get { return _velocity.x; } set { _velocity.Set(value, _velocity.x); } }
        public Vector2 Velocity { get { return _velocity; } set { _velocity = value; } }

        public bool IsGrounded { private set; get; }
        public bool IsHeadBonked { private set; get; }
        Collider2D _collider;
        Vector2 _velocity;
        Vector2 _oldPerpendicular;
        LayerMask _groundLayer;

        // Start is called before the first frame update
        void Start()
        {
            //Application.targetFrameRate = 25;
            _groundLayer = LayerMask.GetMask("Ground");
            _collider = GetComponent<Collider2D>();
        }

        // Update is called once per frame
        void Update()
        {
            CalculateVelocity();
            CalculateGravity();
        }

        void CalculateVelocity()
        {
            float xDelta;
            if ((TargetXVelocity > 0 && _velocity.x > 0 && TargetXVelocity > _velocity.x) || (TargetXVelocity < 0 && _velocity.x < 0 && TargetXVelocity < _velocity.x))
            {
                xDelta = XAcceleration;
            }
            else
            {
                xDelta = XDeceleration;
            }
            float x = Mathf.MoveTowards(_velocity.x, TargetXVelocity, xDelta * Time.deltaTime * TurnSpeed);
            float y = IsGrounded ? Mathf.Max(_velocity.y, 0) : Mathf.MoveTowards(_velocity.y, TerminalVelocity, YAcceleration * Time.deltaTime);
            _velocity = new(x, y);
        }

        public Vector2 TestVelocity;
        void CalculateGravity()
        {

            CheckIfGrounded();
            
            if (IsGrounded && _velocity.y <= 0)
            {
                HandleSlopesHorizontal();
            }
            else
            {
                HandleCollisionAirborne();
            }

            if (Physics2D.OverlapBox(transform.position, _collider.bounds.size, 0, _groundLayer))
            {
                int iterations = 0;
                //Vector2 oldPosition = transform.position;
                while (Physics2D.OverlapBox(transform.position, _collider.bounds.size + Vector3.one * 0.05f, 0, _groundLayer))
                {
                    iterations++;
                    float angle = (iterations * 20) % 360;
                    Vector2 offsetPosition = transform.position + Matrix4x4.Rotate(Quaternion.Euler(0, 0, angle)).MultiplyVector(Vector3.up).normalized * iterations / 400;
                    transform.position = offsetPosition;
                    //Debug.DrawLine(oldPosition, offsetPosition, Color.red);
                    //oldPosition = offsetPosition;
                }
                if (_velocity.y > 0f) _velocity.y = 0f;
            }
        }

        Vector2 debug3;
        void HandleSideCollisions(bool fixMe = false)
        {
            Debug.DrawRay(debug3, Vector2.up, Color.red);
            float direction = IsHeadBonked ? 1 : -1;
            Vector2 wallCheck = new(_collider.bounds.size.x / 2 + 0.07f, _collider.bounds.size.y - 0.3f);
            Collider2D leftHit = Physics2D.OverlapBox((Vector2)transform.position + Vector2.left * _collider.bounds.size.y / 4, wallCheck, 0, _groundLayer);
            Collider2D rightHit = Physics2D.OverlapBox((Vector2)transform.position + Vector2.right * _collider.bounds.size.y / 4, wallCheck, 0, _groundLayer);
            if (leftHit)
            {
                //Debug.Log("left");
                _velocity.x = Mathf.Max(0f, _velocity.x);
                if (fixMe)
                {
                    float offset = leftHit.ClosestPoint(transform.position + Vector3.left * _collider.bounds.size.x / 2 + Vector3.up * direction * _collider.bounds.size.y / 2).x + _collider.bounds.size.x / 2 + 0.05f;
                    debug3 = leftHit.ClosestPoint(transform.position + Vector3.left * _collider.bounds.size.x / 2 + Vector3.up * direction * _collider.bounds.size.y / 2);
                    transform.position = new(offset, transform.position.y, transform.position.z);
                }
            }
            else if (rightHit)
            {
                //Debug.Log("right");
                _velocity.x = Mathf.Min(0f, _velocity.x);
                if (fixMe)
                {
                    float offset = rightHit.ClosestPoint(transform.position + Vector3.right * _collider.bounds.size.x / 2 + Vector3.up * direction * _collider.bounds.size.y / 2).x - _collider.bounds.size.x / 2 - 0.05f;
                    debug3 = rightHit.ClosestPoint(transform.position + Vector3.right * _collider.bounds.size.x / 2 + Vector3.up * direction * _collider.bounds.size.y / 2);
                    transform.position = new(offset, transform.position.y, transform.position.z);
                }
            }
        }

        void HandleCollisionAirborne()
        {
            HandleSideCollisions();
            Debug.DrawRay(transform.position, Vector2.up, Color.green);
            Vector2 lastPosition = transform.position;
            Vector2 direction = _velocity.normalized;


            RaycastHit2D hit = Physics2D.BoxCast(lastPosition, _collider.bounds.size, 0, direction, Mathf.Infinity, _groundLayer);
            if (!hit)
            {
                transform.position += (Vector3)_velocity * Time.deltaTime;
            }
            else if ((Vector2)transform.position != hit.centroid)
            {
                Collider2D leftCheck = Physics2D.OverlapBox(hit.centroid + Vector2.left * _collider.bounds.size.x / 4, new(_collider.bounds.size.x / 2, _collider.bounds.size.y), 0, _groundLayer);
                Collider2D rightCheck = Physics2D.OverlapBox(hit.centroid + Vector2.right * _collider.bounds.size.x / 4, new(_collider.bounds.size.x / 2, _collider.bounds.size.y), 0, _groundLayer);

                Vector2 angle = new(Mathf.Abs(direction.x), Mathf.Abs(direction.y));
                float angleMultiplier;
                float signedAngle = Vector2.SignedAngle(Vector2.right, angle);
                float topAngleMultiplier = 0.05f / Mathf.Sin(signedAngle * Mathf.Deg2Rad);
                float sideAngleMultiplier = 0.05f / Mathf.Cos(signedAngle * Mathf.Deg2Rad);

                if ((!leftCheck || !rightCheck) && Mathf.Abs(direction.x) > 0.25f)
                {
                    angleMultiplier = sideAngleMultiplier;
                }
                else
                {
                    angleMultiplier = topAngleMultiplier;
                }
                
                Vector2 collidedPosition = hit.centroid - direction * angleMultiplier - (Vector2)transform.position;
                Vector2 uncollidedPosition = _velocity * Time.deltaTime;

                if (collidedPosition.magnitude < uncollidedPosition.magnitude)
                {
                    if (Vector2.Dot(collidedPosition, direction) <= 0)
                    {
                        //Debug.Log("ho");
                        _velocity.x = 0f;
                    }
                    //Debug.Log("beyond");
                    transform.position += (Vector3)collidedPosition;
                    
                    if (_velocity.y > 0f && angleMultiplier == topAngleMultiplier) _velocity.y = 0f;
                }
                else
                {
                    transform.position += (Vector3)uncollidedPosition;
                }
            }
        }

        void CheckIfGrounded()
        {
            bool grounded = CheckForGround();
            if (IsGrounded != grounded)
            {
                if (grounded && _velocity.y < 0f) _velocity.y = 0f;
            }
            IsGrounded = grounded;
        }

        bool CheckForGround()
        {
            Vector2 groundCheck = new(_collider.bounds.size.x - 0.03f, 0.3f);
            return Physics2D.OverlapBox((Vector2)transform.position + Vector2.down * _collider.bounds.size.y / 2, groundCheck, 0, _groundLayer);
        }

        void HandleSlopesHorizontal()
        {
            Vector2 lastPosition = (Vector2)transform.position;
            float distance = _velocity.x * Time.deltaTime;


            Vector2 perpendicular = GetGroundPerpendicular();
            Vector2 perpendicular2 = GetGroundPerpendicular(true);

            Debug.DrawRay(transform.position, perpendicular, Color.blue);
            Debug.DrawRay(transform.position, _oldPerpendicular, Color.green);

            RaycastHit2D hit = Physics2D.BoxCast(lastPosition, _collider.bounds.size, 0, perpendicular, Mathf.Infinity, _groundLayer);
            RaycastHit2D hit2 = Physics2D.BoxCast(lastPosition, _collider.bounds.size, 0, perpendicular2, Mathf.Infinity, _groundLayer);

            if (hit && hit2)
            {
                bool useSecondaryPerpendicular = (hit.centroid - (Vector2)transform.position).magnitude < (hit2.centroid - (Vector2)transform.position).magnitude;
                Vector2 angle = useSecondaryPerpendicular ? perpendicular2 : perpendicular;
                Vector2 relativeAngle = _velocity.x < 0 ? Vector2.up : Vector2.right;
                float signedAngle = Vector2.SignedAngle(relativeAngle, angle);
                
                float angleMultiplier = 0.05f / Mathf.Cos(signedAngle * Mathf.Deg2Rad);
                
                Vector2 collidedPosition;
                Vector2 uncollidedPosition;
                if (useSecondaryPerpendicular)
                {
                    collidedPosition = hit2.centroid - perpendicular2 * angleMultiplier - (Vector2)transform.position;
                    uncollidedPosition = perpendicular2 * distance;
                }
                else
                {
                    collidedPosition = hit.centroid - perpendicular * angleMultiplier - (Vector2)transform.position;
                    uncollidedPosition = perpendicular * distance;
                }

                if (collidedPosition.magnitude < uncollidedPosition.magnitude)
                {
                    transform.position += (Vector3)collidedPosition;

                    distance -= collidedPosition.magnitude;
                    perpendicular = GetGroundPerpendicular();

                    hit = Physics2D.BoxCast(lastPosition, _collider.bounds.size, 0, perpendicular, Mathf.Infinity, _groundLayer);

                    collidedPosition = hit.centroid - perpendicular * angleMultiplier - (Vector2)transform.position;
                    uncollidedPosition = perpendicular * distance;
                    if (collidedPosition.magnitude > uncollidedPosition.magnitude)
                    {
                        transform.position += (Vector3)uncollidedPosition;
                    }
                    else
                    {
                        _velocity.x = 0f;
                    }
                }
                else
                    transform.position += (Vector3)uncollidedPosition;
            }
            else if (!hit2)
            {
                transform.position += (Vector3)perpendicular * distance;
            }
            else
            {
                transform.position += (Vector3)perpendicular2 * distance;
            }

            Vector2 groundedPosition = Physics2D.BoxCast(transform.position, _collider.bounds.size, 0, Vector2.down, _collider.bounds.size.y + 0.4f + Time.deltaTime * 10, _groundLayer).centroid;
            
            if (groundedPosition == Vector2.zero) return;
            
            if ((Vector2)transform.position != groundedPosition)
            {
                transform.position = groundedPosition + Vector2.up * 0.05f;
            }
            else
            {
                const int groundCheckPrecision = 100;
                const float groundCheckIntervals = 1f / groundCheckPrecision;
                float highestPoint = float.MinValue;
                for (int i = 0; i <= groundCheckPrecision; i++)
                {
                    RaycastHit2D raycastHit = Physics2D.Raycast(transform.position + Vector3.left * _collider.bounds.size.x / 2 * (1 - groundCheckIntervals * i * 2), Vector2.down, Mathf.Infinity, _groundLayer);
                    if (highestPoint < raycastHit.point.y)
                    {
                        highestPoint = raycastHit.point.y;
                    }
                    Debug.DrawLine(transform.position + Vector3.left * _collider.bounds.size.x / 2 * (1 - groundCheckIntervals * i * 2), raycastHit.point, Color.black);
                }
                transform.position = new(transform.position.x, highestPoint + _collider.bounds.size.y / 2 + 0.05f);
            }
        }

        Vector2 GetGroundPerpendicular(bool backCheck = false)
        {
            float rayLength = _collider.bounds.size.y / 2 + 0.06f;

            float castVerticalDirection = _velocity.y > 0 ? 1 : -1;
            float castHorizontalDirection = _velocity.x > 0 ? 1 : -1;
            Vector2 castOrigin = new(transform.position.x + (_collider.bounds.size.x / 2 + (backCheck ? -0.01f : 0.01f)) * castHorizontalDirection, transform.position.y);

            Vector2 direction = Vector2.up * castVerticalDirection;
            RaycastHit2D hit = Physics2D.Raycast(castOrigin, direction, rayLength, _groundLayer);
            Vector2 normal = Vector2.up;
            if (hit)
            {
                Debug.DrawRay(hit.centroid, Vector3.up, Color.black);
                normal = hit.normal;
            }

            return -Vector2.Perpendicular(normal);
        }
    }
}
