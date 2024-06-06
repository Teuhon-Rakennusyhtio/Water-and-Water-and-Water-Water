using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class Electricity : MonoBehaviour
    {
        float _timer = 0;

        [SerializeField] float _onDuration = 3;
        [SerializeField] float _offDuration = 2;
        [SerializeField] bool _isPowered = true;

        SpriteRenderer _electricitySprite;
        Collider2D _collider;

        void Start()
        {

            _electricitySprite = GetComponent<SpriteRenderer>();
            _collider = GetComponent<Collider2D>();

            _electricitySprite.enabled = _isPowered;
            _collider.enabled = _isPowered;

        }

        // Update is called once per frame
        void Update()
        {
            _timer += Time.deltaTime;
            if(_isPowered&&_timer>_onDuration)
            {
                _timer = 0;
                _electricitySprite.enabled = false;
                _collider.enabled = false;
                _isPowered = false;
            }

            if(!_isPowered&&_timer>_offDuration)
            {
                _timer = 0;
                _electricitySprite.enabled = true;
                _collider.enabled = true;
                _isPowered = true;

            }

        }
    }
}
