using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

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

        public bool IsGrounded { private set; get; }
        Collider2D _collider;
        Vector2 _velocity;
        LayerMask _groundLayer;

        // Start is called before the first frame update
        void Start()
        {
            //Application.targetFrameRate = 5;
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

            CheckIfGrounded();

            if (IsGrounded && _velocity.y <= 0)
            {
                HandleSlopesHorizontal();
            }
            else
            {
                Vector2 lastPosition = transform.position;
                Vector2 direction = _velocity.normalized;
                float distance = _velocity.magnitude * Time.deltaTime;
                float groundedOffset = IsGrounded ? 0.01f : 0f;
                RaycastHit2D hit = Physics2D.BoxCast(lastPosition + direction * groundedOffset, _collider.bounds.size, 0, direction, distance, LayerMask.GetMask("Ground"));
                if (!hit)
                {
                    transform.position += (Vector3)_velocity * Time.deltaTime;
                }
                else
                {
                    Debug.Log("yes");
                    transform.position = hit.centroid;
                    //HandleSlopesHorizontal();
                }
            }
        }

        void CheckIfGrounded()
        {
            Vector2 groundCheck = new(_collider.bounds.size.x, _collider.bounds.size.y / 2 + 0.01f);
            bool grounded = Physics2D.OverlapBox((Vector2)transform.position - Vector2.up * _collider.bounds.size.y / 4, groundCheck, 0, _groundLayer);
            if (IsGrounded != grounded)
            {
                Debug.Log($"Grounded: {grounded}");
                if (grounded) _velocity.y = 0;
            }
            IsGrounded = grounded;
            //Debug.Log(IsGrounded);
        }

        void HandleSlopesHorizontal()
        {
            Vector2 lastPosition = (Vector2)transform.position + Vector2.up * 0.001f;
            float distance = _velocity.x * Time.deltaTime;
            float rayLength = _collider.bounds.size.y / 2 + 0.02f;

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
                castOrigin = new(transform.position.x + (_collider.bounds.size.x / 2 + 0.01f) * -castHorizontalDirection, transform.position.y);
                hit = Physics2D.Raycast(castOrigin, direction, rayLength, _groundLayer);
                Debug.DrawRay(castOrigin, direction * rayLength, Color.red);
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

            hit = Physics2D.BoxCast(lastPosition, _collider.bounds.size * 0.999f, 0, perpendicular, distance, _groundLayer);

            if (!hit)
            {
                transform.position += (Vector3)perpendicular * distance;
            }
            else
            {
                Debug.Log("suck");
                transform.position = hit.centroid;
            }
        }
    }
}
