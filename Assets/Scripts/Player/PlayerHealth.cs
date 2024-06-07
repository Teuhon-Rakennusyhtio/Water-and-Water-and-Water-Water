using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] BoxCollider2D _collider;
        Dasher _dasher;
        LayerMask _damageLayer, _checkpointLayer;
        Checkpoint _lastCheckpoint;
        bool _isAlive = true;
        // Start is called before the first frame update
        void Start()
        {
            _dasher = GetComponentInChildren<Dasher>();
            _damageLayer = LayerMask.GetMask("Damage");
            _checkpointLayer = LayerMask.GetMask("Checkpoint");
        }

        // Update is called once per frame
        void Update()
        {
            if (_isAlive && Physics2D.OverlapBox(_collider.transform.position, _collider.bounds.size, 0, _damageLayer))
            {
                Die();
            }

            Collider2D checkpoint = Physics2D.OverlapBox(_collider.transform.position, _collider.bounds.size, 0, _checkpointLayer);
            if (checkpoint != null)
            {
                Checkpoint newCheckpoint = checkpoint.GetComponent<Checkpoint>();
                if (newCheckpoint != _lastCheckpoint)
                {
                    newCheckpoint.Entered();
                    _lastCheckpoint = newCheckpoint;
                }
            }
        }

        public void Die()
        {
            _lastCheckpoint.Respawn(transform);
            _dasher.enabled = false;
            _dasher.enabled = true;
            //Debug.Log("Dead");
        }
    }
}
