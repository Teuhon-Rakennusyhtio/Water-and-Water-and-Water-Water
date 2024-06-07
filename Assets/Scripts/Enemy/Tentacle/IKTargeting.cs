using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace WaWaWW
{
    public class IKTargeting : MonoBehaviour
    {
        [SerializeField] Transform _tentacle;
        [SerializeField] Transform _tentacleRoot;
        [SerializeField] Transform _tentacleTip;
        Transform _player;
        Vector2 _defaultPosition;
        Vector2 _playerVector;
        private float _maxSpeed = 2.4f;
        private float _calculatedSpeed = 0f;
        private float _acceleration = (1.5f - 0.3f) / 5f;
        private float _dragTime;
        private float _sineOffset;
        private bool _isIdle;

        void Awake()
        {
            _player = FindObjectOfType<PlayerController>().transform;
            _defaultPosition = _tentacle.transform.position;
            _isIdle = true;
            Random.InitState((int)transform.position.x + (int)transform.position.y);
            _sineOffset = Random.Range(0.5f, 1.5f);
            Random.InitState((int)System.DateTime.Now.Ticks);
        }

        void LateUpdate()
        {
            _playerVector = new Vector2(_player.transform.position.x, _player.transform.position.y);
            if (Vector2.Distance(_tentacleRoot.transform.position, _playerVector) < 6.3f)
            {
                _isIdle = false;
                if (_calculatedSpeed < _maxSpeed)
                    _calculatedSpeed += _acceleration * Time.fixedDeltaTime;
                CalculateMove(_playerVector, _calculatedSpeed);
                AttemptDrag(_player, _tentacleRoot.transform.position, 1f);
            }
            else if ((Vector2)transform.position != _defaultPosition && !_isIdle)
            {
                CalculateMove(_defaultPosition, _calculatedSpeed);
            }
            else
            {
                _calculatedSpeed = 0f;
                _isIdle = true;
            }

            if (_isIdle)
            {
                CalculateMove(Idle(), 2f);
            }
        }

        void CalculateMove(Vector2 _target, float _speed)
        {
            transform.position = Vector2.MoveTowards(transform.position, _target, _speed * Time.fixedDeltaTime);
        }

        Vector2 Idle()
        {
            return new Vector2(_defaultPosition.x + SineWave(0.4f), _defaultPosition.y);
        }
        void AttemptDrag(Transform _playerTransform, Vector2 _targetPoint, float _speed)
        {
            if (Vector2.Distance(_tentacleTip.transform.position, _playerVector) > 0.85f)
            {
                return;
            }
            _playerTransform.position = Vector2.MoveTowards(_playerTransform.position, _targetPoint, _speed * Time.fixedDeltaTime);
            _dragTime = _dragTime + Time.fixedDeltaTime;
            if (_dragTime > 8f)
                FindObjectOfType<PlayerHealth>().Die();

        }

        float SineWave(float _magnitude)
        {
            return Mathf.Sin(Time.time * _sineOffset) * _magnitude;
        }
    }
}
