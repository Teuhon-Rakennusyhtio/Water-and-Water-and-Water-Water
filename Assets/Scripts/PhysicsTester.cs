using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class PhysicsTester : MonoBehaviour
    {
        [SerializeField] Vector2 _velocity;
        BoxCollider2D _collider;
        LayerMask _groundLayer;

        // Start is called before the first frame update
        void Start()
        {
            _groundLayer = LayerMask.GetMask("Ground");
            _collider = GetComponent<BoxCollider2D>();
        }

        // Update is called once per frame
        void Update()
        {
            Vector2 lastPosition = transform.position;
            Vector2 direction = _velocity.normalized;
            float distance = _velocity.magnitude * Time.deltaTime;

            RaycastHit2D hit = Physics2D.BoxCast(lastPosition, _collider.bounds.size, 0, direction, distance, _groundLayer);
            if (!hit)
            {
                transform.position += (Vector3)_velocity * Time.deltaTime;
            }
            else
            {
                Vector2 position = hit.centroid;

                position -= direction * 0.005f;

                transform.position = position;
                DrawBoxAtPoint(position);
            }
        }

        void DrawBoxAtPoint(Vector2 point)
        {
            Debug.DrawLine(point + Vector2.right * _collider.bounds.size.x / 2 + Vector2.up * _collider.bounds.size.y / 2, point - Vector2.right * _collider.bounds.size.x / 2 + Vector2.up * _collider.bounds.size.y / 2, Color.red);
            Debug.DrawLine(point + Vector2.right * _collider.bounds.size.x / 2 + Vector2.up * _collider.bounds.size.y / 2, point + Vector2.right * _collider.bounds.size.x / 2 - Vector2.up * _collider.bounds.size.y / 2, Color.red);
            Debug.DrawLine(point - Vector2.right * _collider.bounds.size.x / 2 + Vector2.up * _collider.bounds.size.y / 2, point - Vector2.right * _collider.bounds.size.x / 2 - Vector2.up * _collider.bounds.size.y / 2, Color.red);
            Debug.DrawLine(point + Vector2.right * _collider.bounds.size.x / 2 - Vector2.up * _collider.bounds.size.y / 2, point - Vector2.right * _collider.bounds.size.x / 2 - Vector2.up * _collider.bounds.size.y / 2, Color.red);
        }
    }
}
