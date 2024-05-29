using System.Collections;
using System.Collections.Generic;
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
        public float YVelocity { get { return _velocity.y; } set { _velocity.Set(_velocity.x, value); } }
        public float XVelocity { get { return _velocity.x; } set { _velocity.Set(value, _velocity.x); } }

        public bool IsGrounded { private set; get; }
        public bool IsHeadBonked { private set; get; }
        Collider2D _collider;
        Vector2 _velocity;
        Vector2 _lastGoodPosition;
        Vector2 _lastPosition;
        Vector2 _oldPerpendicular;
        LayerMask _groundLayer;
        int _horizontalFixLimit = 0;
        bool _gotStoppedLastFrame;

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
            float xDelta = TargetXVelocity > _velocity.x ? XAcceleration : XDeceleration;
            float x = Mathf.MoveTowards(_velocity.x, TargetXVelocity, xDelta * Time.deltaTime);
            float y = IsGrounded ? Mathf.Max(_velocity.y, 0) : Mathf.MoveTowards(_velocity.y, TerminalVelocity, YAcceleration * Time.deltaTime);
            _velocity = new(x, y);
            //Debug.Log(_velocity);
        }

        void CalculateGravity()
        {
            _lastPosition = transform.position;
            //Debug.Log(_velocity);
            //_velocity.y = 100;

            NudgeToBetterGoUp();

            float oldVelocity = _velocity.y;

            CheckIfGrounded();

            bool wasFauxGrounded = IsGrounded;

            HandleSideCollisions();
            
            if (IsGrounded && !IsHeadBonked && _velocity.y <= 0)
            {
                HandleSlopesHorizontal();
            }
            else
            {
                Vector2 lastPosition = transform.position;
                Vector2 direction = _velocity.normalized;
                float distance = _velocity.magnitude * Time.deltaTime;
                float offset = 0f;

                if (IsGrounded && !IsHeadBonked)
                {
                    offset = 0.01f;
                }
                else if (IsHeadBonked && !IsGrounded)
                {
                    offset = -0.01f;
                }

                RaycastHit2D hit = Physics2D.BoxCast(lastPosition + Vector2.one * 0.02f, _collider.bounds.size, 0, direction, distance, _groundLayer);
                if (!hit)
                {
                    transform.position += (Vector3)_velocity * Time.deltaTime;
                }
                else
                {
                    //Debug.Log("yes");
                    transform.position = hit.centroid;
                    Vector3 backVector = (transform.position - (Vector3)lastPosition).normalized;
                    Debug.DrawRay(transform.position, backVector, Color.black);
                    /*for (int i = 0; i < 3000; i++)
                    {
                        if (!CheckIfInsideGround(0.02f))
                        {
                            i = 3000;
                            Debug.Log(transform.position);
                        }
                        else
                        {
                            transform.position -= backVector * 0.005f;
                            //transform.position = Vector3.MoveTowards(transform.position, lastPosition, 0.005f);
                        }

                        if (i == 2999)
                        {
                            Debug.Log("ug");
                        }
                    }*/
                    HandleSideCollisions(true);
                    //transform.position = hit.centroid - direction * offset * 2f;
                    _gotStoppedLastFrame = true;
                    //HandleSlopesHorizontal();
                }
            }

            CheckIfHeadBonked();

            HandleSideCollisions(true);

            CheckIfGrounded();
            CheckIfHeadBonked();

            if (CheckIfInsideGround(-0.02f))
            {
                transform.position += Vector3.up * 0.01f;
            }
            
            if (IsGrounded && IsHeadBonked)
            {
                if (CheckIfInsideGround())
                {
                    transform.position = _lastGoodPosition;
                }
                Debug.Log("fail");
            }
            else if (!_gotStoppedLastFrame && !CheckIfInsideGround(-0.005f))
            {
                _lastGoodPosition = transform.position;
            }

            if (wasFauxGrounded && !CheckForGround())
                _velocity.y = oldVelocity;

            _gotStoppedLastFrame = false;
        }

        bool CheckIfInsideGround(float offset = -0.01f)
        {
            return Physics2D.OverlapBox(transform.position, (Vector2)_collider.bounds.size + Vector2.one * offset, 0, _groundLayer);
        }

        void NudgeToBetterGoUp()
        {
            if (_velocity.y <= 0f) return;

            float radius = _collider.bounds.size.x / 2 + 0.005f;
            float offset = 0.09f;
            float rayLength = _velocity.y * Time.deltaTime * 20;
            Vector2 colliderTop = transform.position + Vector3.up * _collider.bounds.size.y / 2;
            if (Physics2D.Raycast(colliderTop + Vector2.right * radius, Vector2.up, rayLength / 2, _groundLayer) &&
                !Physics2D.Raycast(colliderTop + Vector2.right * (radius - offset), Vector2.up, rayLength, _groundLayer))
            {
                transform.position += Vector3.left * offset;
            }
            if (Physics2D.Raycast(colliderTop + Vector2.left * radius, Vector2.up, rayLength / 2, _groundLayer) &&
                !Physics2D.Raycast(colliderTop + Vector2.left * (radius - offset), Vector2.up, rayLength, _groundLayer))
            {
                transform.position += Vector3.right * offset;
            }
        }

        Vector2 debug3;
        void HandleSideCollisions(bool fixMe = false)
        {
            Debug.DrawRay(debug3, Vector2.up, Color.red);
            float direction = IsHeadBonked ? 1 : -1;
            Vector2 groundCheck = new(_collider.bounds.size.x / 2 + 0.3f, _collider.bounds.size.y - 0.4f);
            Collider2D leftHit = Physics2D.OverlapBox((Vector2)transform.position + Vector2.left * _collider.bounds.size.y / 4, groundCheck, 0, _groundLayer);
            Collider2D rightHit = Physics2D.OverlapBox((Vector2)transform.position + Vector2.right * _collider.bounds.size.y / 4, groundCheck, 0, _groundLayer);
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
                //if (fixMe) transform.position += Vector3.left * 0.0105f;
                if (fixMe)
                {
                    float offset = rightHit.ClosestPoint(transform.position + Vector3.right * _collider.bounds.size.x / 2 + Vector3.up * direction * _collider.bounds.size.y / 2).x - _collider.bounds.size.x / 2 - 0.05f;
                    debug3 = rightHit.ClosestPoint(transform.position + Vector3.right * _collider.bounds.size.x / 2 + Vector3.up * direction * _collider.bounds.size.y / 2);
                    transform.position = new(offset, transform.position.y, transform.position.z);
                }
            }
        }

        void CheckIfGrounded()
        {
            bool grounded = CheckForGround();
            if (IsGrounded != grounded)
            {
                Debug.Log($"Grounded: {grounded}");
                if (grounded && _velocity.y < 0f) _velocity.y = 0f;
            }
            IsGrounded = grounded;
            //Debug.Log(IsGrounded);
        }

        bool CheckForGround()
        {
            Vector2 groundCheck = new(_collider.bounds.size.x, 0.01f);
            return Physics2D.OverlapBox((Vector2)transform.position + Vector2.down * _collider.bounds.size.y / 2, groundCheck, 0, _groundLayer);
        }

        void CheckIfHeadBonked()
        {
            //if (_velocity.y <= -0.05f) return;
            Vector2 ceilingCheck = new(_collider.bounds.size.x - 0.02f, _collider.bounds.size.y / 2 + 0.02f);
            Vector3 startPosition = transform.position;
            bool bonked = Physics2D.OverlapBox((Vector2)transform.position + Vector2.up * _collider.bounds.size.y / 4, ceilingCheck, 0, _groundLayer);
            if (IsHeadBonked != bonked)
            {
                Debug.Log($"Bonked: {bonked}");
                if (bonked && _velocity.y > 0f) _velocity.y = 0;
            }

            if (bonked)
            {
                for (int i = 0; i < 2000; i++)
                {
                    if (i == 1999)
                    {
                        Debug.Log("You can (not) unbonk");
                    }

                    transform.position += Vector3.down * 0.005f;
                    
                    if (!CheckIfInsideGround(0.015f))
                    {
                        i = 2000;
                    }
                    
                }
                if (Vector2.Distance(transform.position, _lastPosition) > 1)
                {
                    Vector3 direction = ((Vector3)_lastPosition - startPosition).normalized;
                    transform.position = startPosition;
                    for (int i = 0; i < 2000; i++)
                    {
                        if (!CheckIfInsideGround())
                        {
                            i = 2000;
                        }
                        else
                        {
                            transform.position += direction * 0.005f;
                        }
                    }
                    Debug.Log(direction);
                    Debug.DrawRay(transform.position, direction, Color.black);
                    transform.position = _lastPosition;
                }
            }
            IsHeadBonked = bonked;
        }

        Vector2 debug, debug2;
        void HandleSlopesHorizontal(float precision = 1f)
        {
            Debug.DrawRay(debug, Vector2.up, Color.magenta);
            Debug.DrawRay(debug2, Vector2.up, Color.cyan);
            Vector2 lastPosition = (Vector2)transform.position + Vector2.up * 0.0005f;
            float distance = _velocity.x * Time.deltaTime * precision;
            float rayLength = _collider.bounds.size.y / 2 + 0.03f;

            float castVerticalDirection = _velocity.y > 0 ? 1 : -1;
            float castHorizontalDirection = _velocity.x > 0 ? 1 : -1;
            Vector2 castOrigin = new(transform.position.x + (_collider.bounds.size.x / 2 + 0.01f) * castHorizontalDirection, transform.position.y);

            Vector2 direction = Vector2.up * castVerticalDirection;
            RaycastHit2D hit = Physics2D.Raycast(castOrigin, direction, rayLength, _groundLayer);

            Debug.DrawRay(castOrigin, direction * rayLength, Color.red);

            Vector2 normal = Vector2.up;
            if (hit)
            {
                Debug.DrawRay(hit.centroid, Vector3.up, Color.black);
                normal = hit.normal;
            }
            else
            {
                castOrigin = new(transform.position.x + (_collider.bounds.size.x / 2 - 0.01f) * -castHorizontalDirection, transform.position.y);
                hit = Physics2D.Raycast(castOrigin, direction, rayLength + 0.25f, _groundLayer);
                Debug.DrawRay(castOrigin, direction * (rayLength + 0.25f), Color.red);
                if (hit)
                    normal = hit.normal;
            }

/*
            if (normal != Vector2.up)
            {
                float distanceToGround = hit.collider.Distance(_collider).distance;
                if (distanceToGround < 0)
                {
                    transform.position += Vector3.up * castVerticalDirection * distanceToGround;
                }
            }
*/

            Vector2 perpendicular = -Vector2.Perpendicular(normal);

            Debug.DrawRay(transform.position, perpendicular, Color.blue);
            Debug.DrawRay(transform.position, _oldPerpendicular, Color.green);

            hit = Physics2D.BoxCast(lastPosition, (Vector2)_collider.bounds.size - Vector2.one * 0.005f, 0, perpendicular, distance, _groundLayer);

            Vector3 oldPosition;

            if (!hit)
            {
                transform.position += (Vector3)perpendicular * distance;
                oldPosition = transform.position;
                _oldPerpendicular = perpendicular;
                for (int i = 0; i < 400; i++)
                {
                    if (i == 399) transform.position = oldPosition;
                    if (!CheckForGround())
                    {
                        transform.position -= (Vector3)perpendicular * distance * 0.0025f;
                    }
                    else
                    {
                        i = 400;
                    }
                }
                _horizontalFixLimit = 0;
            }
            else
            {
                //Debug.Log("suck");
                //debug = hit.point;
                //debug2 = hit.centroid - perpendicular * castHorizontalDirection * 0.01f;
                //transform.position = hit.centroid - perpendicular * castHorizontalDirection * 0.005f;
                
                hit = Physics2D.Raycast(castOrigin - Vector2.right * castHorizontalDirection * 0.01f, direction, rayLength, _groundLayer);


                perpendicular = -Vector2.Perpendicular(hit.normal);

                hit = Physics2D.BoxCast(lastPosition, (Vector2)_collider.bounds.size - Vector2.one * 0.005f, 0, perpendicular, distance, _groundLayer);

                if (hit)
                {
                    perpendicular = Vector2.right;
                }

                transform.position += (Vector3)perpendicular * distance;

                oldPosition = transform.position;
                for (int i = 0; i < 400; i++)
                {
                    if (i == 399) transform.position = oldPosition;
                    if (!CheckForGround())
                    {
                        transform.position -= 0.0025f * distance * (Vector3)perpendicular;
                    }
                    else
                    {
                        i = 400;
                    }
                }
                _horizontalFixLimit = 0;

                if (Mathf.Abs(perpendicular.y) > 0.2f && CheckIfInsideGround(-0.005f))
                {
                    transform.position += Vector3.up * 0.01f;
                }

                _gotStoppedLastFrame = true;
            }
        }
    }
}
