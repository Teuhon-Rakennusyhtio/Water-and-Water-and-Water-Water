using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class Dasher : MonoBehaviour
    {
        [SerializeField] Transform _indicatorBase, _indicatorPointer;
        LayerMask _dashableLayer;
        CircleCollider2D _dashRadius;
        // Start is called before the first frame update
        void Start()
        {
            _dashableLayer = LayerMask.GetMask("Dashable");
            _dashRadius = GetComponent<CircleCollider2D>();
        }

        // Update is called once per frame
        void Update()
        {
            Collider2D[] dashables = Physics2D.OverlapCircleAll(transform.position, _dashRadius.radius, _dashableLayer);
            if (dashables.Length > 0)
            {
                _indicatorBase.localScale = Vector3.one;
                Vector2 usedDashable;
                float distance = 999;
                foreach (var dashable in dashables)
                {
                    Vector2 closestPoint = dashable.ClosestPoint(transform.position);
                    float pointDistance = Vector2.Distance(closestPoint, transform.position);
                    if (pointDistance < distance)
                    {
                        distance = pointDistance;
                        usedDashable = closestPoint;
                    }
                }

                
            }
            else
            {
                _indicatorBase.localScale = Vector3.zero;
            }
        }
    }
}
