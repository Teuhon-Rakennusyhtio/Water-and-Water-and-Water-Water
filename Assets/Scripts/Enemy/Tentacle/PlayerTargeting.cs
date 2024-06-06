using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace WaWaWW
{
    public class PlayerTargeting : MonoBehaviour
    {
        [SerializeField] Transform _player;
        [SerializeField] Transform _tentacle;
        Vector2 _defaultPosition;
        Vector2 _playerVector;
        private float _maxSpeed = 1f;
        private float _calculatedSpeed = 0f;
        private float _acceleration = (1.5f - 0.3f) / 5f;

        void Awake()
        {
            _defaultPosition = _tentacle.transform.position;
            Debug.Log(_defaultPosition);
        }

        void LateUpdate()
        {
            _playerVector = new Vector2(_player.transform.position.x, _player.transform.position.y);
            if (Vector2.Distance(_defaultPosition, _playerVector) < 7f)
            {
                if (_calculatedSpeed < 2f)
                    _calculatedSpeed += _acceleration * Time.fixedDeltaTime;
                ReachForPlayer(_calculatedSpeed);
            }
            else if (_defaultPosition != (Vector2)transform.position)
            {
                ReturnToDefaultPosition(_calculatedSpeed);
            }
            else
            {
                _calculatedSpeed = 0f;
                // transform.position = new Vector2(_defaultPosition.x + Random.Range(-1f, 1f), _defaultPosition.x + Random.Range(-1f, 1f));
            }
            Debug.Log(_calculatedSpeed);
        }

        void ReachForPlayer(float _speed)
        {
            transform.position = Vector2.MoveTowards(transform.position, _playerVector, _speed * Time.fixedDeltaTime);
        }

        void ReturnToDefaultPosition(float _speed)
        {
            transform.position = Vector2.MoveTowards(transform.position, _defaultPosition, _speed * Time.fixedDeltaTime);
        }

        public float SineWave()
        {
            return Mathf.Sin(Time.time * 2) * 0.1f;
        }
    }
}
