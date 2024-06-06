using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class Trail : MonoBehaviour
    {
        [SerializeField] SpriteRenderer _referenceSprite;
        [SerializeField] SpriteRenderer[] _trailParts;
        public bool TrailEnabled { get; set; }
        Vector2 _oldPosition;
        int _usedSpriteIndex = 0;

        // Start is called before the first frame update
        void Start()
        {
            _oldPosition = transform.position;
            foreach (var part in _trailParts)
            {
                part.transform.parent = null;
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (Vector2.Distance(transform.position, _oldPosition) > 0.5f && TrailEnabled)
            {
                SpriteRenderer newPart = GetTrailPart();
                newPart.sprite = _referenceSprite.sprite;
                newPart.transform.SetPositionAndRotation(_referenceSprite.transform.position, _referenceSprite.transform.rotation);
                newPart.flipX = _referenceSprite.flipX;
                newPart.flipY = _referenceSprite.flipY;
                newPart.color = new(newPart.color.r, newPart.color.g, newPart.color.b, 0.5f);

                _oldPosition = transform.position;
            }
            foreach (var part in _trailParts)
            {
                part.color = new(part.color.r, part.color.g, part.color.b, Mathf.MoveTowards(part.color.a, 0f, Time.deltaTime));
            }
        }

        SpriteRenderer GetTrailPart()
        {
            SpriteRenderer sprite = _trailParts[_usedSpriteIndex];
            _usedSpriteIndex++;
            if (_usedSpriteIndex >= _trailParts.Length)
            {
                _usedSpriteIndex = 0;
            }
            return sprite;
        }
    }
}
