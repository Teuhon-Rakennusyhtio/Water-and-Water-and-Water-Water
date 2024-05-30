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
            Application.targetFrameRate = 25;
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
            float x = Mathf.MoveTowards(_velocity.x, TargetXVelocity, xDelta * Time.deltaTime * TurnSpeed);
            float y = IsGrounded ? Mathf.Max(_velocity.y, 0) : Mathf.MoveTowards(_velocity.y, TerminalVelocity, YAcceleration * Time.deltaTime);
            _velocity = new(x, y);
            //Debug.Log(_velocity);
        }

        public Vector2 TestVelocity;
        void CalculateGravity()
        {
            //_velocity = TestVelocity;
            _lastPosition = transform.position;

            //NudgeToBetterGoUp();

            float oldVelocity = _velocity.y;

            CheckIfGrounded();

            bool wasFauxGrounded = IsGrounded;

            //HandleSideCollisions();
            
            if (IsGrounded && !IsHeadBonked && _velocity.y <= 0)
            {
                HandleSlopesHorizontal();
                //HandleSideCollisions(true);
            }
            else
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

                    //Collider2D topCheck = Physics2D.OverlapBox(hit.centroid + Vector2.up * _collider.bounds.size.y / 4, new(_collider.bounds.size.x, _collider.bounds.size.y / 2), 0, _groundLayer);
                    Collider2D leftCheck = Physics2D.OverlapBox(hit.centroid + Vector2.left * _collider.bounds.size.x / 4, new(_collider.bounds.size.x / 2, _collider.bounds.size.y), 0, _groundLayer);
                    Collider2D rightCheck = Physics2D.OverlapBox(hit.centroid + Vector2.right * _collider.bounds.size.x / 4, new(_collider.bounds.size.x / 2, _collider.bounds.size.y), 0, _groundLayer);
                    //Collider2D bottomCheck = Physics2D.OverlapBox(hit.centroid + Vector2.down * _collider.bounds.size.y / 4, new(_collider.bounds.size.x, _collider.bounds.size.y / 2), 0, _groundLayer);

                    //Debug.Log($"Top: {topCheck != null}, Left: {leftCheck != null}, Right: {rightCheck != null}, Bottom: {bottomCheck != null},");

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
                    
                    //Debug.Log(angleMultiplier);
                    Vector2 collidedPosition = hit.centroid - direction * angleMultiplier - (Vector2)transform.position;
                    Vector2 uncollidedPosition = _velocity * Time.deltaTime;

                    //Debug.Log(collidedPosition + " " + uncollidedPosition);
                    //Debug.Log(direction);
                    if (collidedPosition.magnitude < uncollidedPosition.magnitude)
                    {
                        Debug.Log("beyond");
                        transform.position += (Vector3)collidedPosition;
                    }
                    else
                        transform.position += (Vector3)uncollidedPosition;

                    _gotStoppedLastFrame = true;
                }
            }

            CheckIfHeadBonked();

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
            Vector2 wallCheck = new(_collider.bounds.size.x / 2 + 0.07f, _collider.bounds.size.y - 0.4f);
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
            Vector2 groundCheck = new(_collider.bounds.size.x, 0.2f);
            return Physics2D.OverlapBox((Vector2)transform.position + Vector2.down * _collider.bounds.size.y / 2, groundCheck, 0, _groundLayer);
        }

        void CheckIfHeadBonked()
        {
            //if (_velocity.y <= -0.05f) return;
            Vector2 ceilingCheck = new(_collider.bounds.size.x, _collider.bounds.size.y / 2 + 0.02f);
            Vector3 startPosition = transform.position;
            bool bonked = Physics2D.OverlapBox((Vector2)transform.position + Vector2.up * _collider.bounds.size.y / 2, ceilingCheck, 0, _groundLayer);
            if (IsHeadBonked != bonked)
            {
                Debug.Log($"Bonked: {bonked}");
            }
            if (bonked && _velocity.y > 0f) _velocity.y = 0;

            /*if (bonked)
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
            }*/
            IsHeadBonked = bonked;
        }

        Vector2 debug, debug2;
        void HandleSlopesHorizontal()
        {
            Debug.DrawRay(debug, Vector2.up, Color.magenta);
            Debug.DrawRay(debug2, Vector2.up, Color.cyan);
            Vector2 lastPosition = (Vector2)transform.position;// + Vector2.up * 0.0005f;
            float distance = _velocity.x * Time.deltaTime;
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


            Vector2 perpendicular = -Vector2.Perpendicular(normal);

            Debug.DrawRay(transform.position, perpendicular, Color.blue);
            Debug.DrawRay(transform.position, _oldPerpendicular, Color.green);

            /*transform.position += (Vector3)perpendicular * distance;

            if (!hit)
                castOrigin = new(transform.position.x + (_collider.bounds.size.x / 2 - 0.01f) * -castHorizontalDirection, transform.position.y);
            else
                castOrigin = new(transform.position.x + (_collider.bounds.size.x / 2 + 0.01f) * castHorizontalDirection, transform.position.y);

            hit = Physics2D.Raycast(castOrigin, direction, rayLength, _groundLayer);

            if (hit)
                transform.position = new(transform.position.x, hit.point.y + _collider.bounds.size.y / 2 + 0.05f);
            
            return;*/

            hit = Physics2D.BoxCast(lastPosition, (Vector2)_collider.bounds.size, 0, perpendicular, Mathf.Infinity, _groundLayer);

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
            }
            else
            {
                //Debug.Log("suck");
                //debug = hit.point;
                //debug2 = hit.centroid - perpendicular * castHorizontalDirection * 0.01f;
                //transform.position = hit.centroid - perpendicular * castHorizontalDirection * 0.005f;
                
                

                //Collider2D topCheck = Physics2D.OverlapBox(hit.centroid + Vector2.up * _collider.bounds.size.y / 4, new(_collider.bounds.size.x, _collider.bounds.size.y / 2), 0, _groundLayer);
                Collider2D leftCheck = Physics2D.OverlapBox(hit.centroid + Vector2.left * _collider.bounds.size.x / 4, new(_collider.bounds.size.x / 2, _collider.bounds.size.y), 0, _groundLayer);
                Collider2D rightCheck = Physics2D.OverlapBox(hit.centroid + Vector2.right * _collider.bounds.size.x / 4, new(_collider.bounds.size.x / 2, _collider.bounds.size.y), 0, _groundLayer);
                //Collider2D bottomCheck = Physics2D.OverlapBox(hit.centroid + Vector2.down * _collider.bounds.size.y / 4, new(_collider.bounds.size.x, _collider.bounds.size.y / 2), 0, _groundLayer);

                //Debug.Log($"Top: {topCheck != null}, Left: {leftCheck != null}, Right: {rightCheck != null}, Bottom: {bottomCheck != null},");

                /*Vector2 angle = new(Mathf.Abs(perpendicular.x), Mathf.Abs(perpendicular.y));
                float angleMultiplier;
                float signedAngle = Vector2.SignedAngle(Vector2.right, angle);
                float topAngleMultiplier = 0.1f / Mathf.Sin(signedAngle * Mathf.Deg2Rad);
                float sideAngleMultiplier = 0.1f / Mathf.Cos(signedAngle * Mathf.Deg2Rad);

                if ((!leftCheck || !rightCheck) && Mathf.Abs(perpendicular.x) > 0.25f)
                {
                    angleMultiplier = sideAngleMultiplier;
                }
                else
                {
                    angleMultiplier = topAngleMultiplier;
                }*/
                
                //Debug.Log(angleMultiplier);
                Vector2 collidedPosition = hit.centroid - perpendicular * 1 - (Vector2)transform.position;
                Vector2 uncollidedPosition = perpendicular * distance;

                //Debug.Log(collidedPosition + " " + uncollidedPosition);
                //Debug.Log(direction);
                if (collidedPosition.magnitude < uncollidedPosition.magnitude)
                {
                    Debug.Log("good and evil");
                    transform.position += (Vector3)collidedPosition;
                }
                else
                    transform.position += (Vector3)uncollidedPosition;



                /*hit = Physics2D.Raycast(castOrigin - Vector2.right * castHorizontalDirection * 0.01f, direction, rayLength, _groundLayer);


                perpendicular = -Vector2.Perpendicular(hit.normal);

                hit = Physics2D.BoxCast(lastPosition, (Vector2)_collider.bounds.size, 0, perpendicular, distance, _groundLayer);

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
                }*/
                //Collider2D ground = Physics2D.OverlapBox(transform.position + Vector3.down * _collider.bounds.size.y / 2, new(_collider.bounds.size.x, 0.4f), 0, _groundLayer);
                //transform.position = new(transform.position.x, ground.ClosestPoint(transform.position).y + _collider.bounds.size.y / 2 + 0.05f);

                _gotStoppedLastFrame = true;
            }
        }
    }
}
