using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace WaWaWW
{
    public class PlayerTargeting : MonoBehaviour
    {
        [SerializeField] PlayerController _player;
        
        void FixedUpdate()
        {
            ReachForPlayer();
        }

        void ReachForPlayer()
        {
            Vector2 _tentacleVector = new Vector2(transform.position.x, transform.position.y);
            Vector2 _playerVector = new Vector2(_player.transform.position.x, _player.transform.position.y);

            Debug.Log(Vector2.Distance(_tentacleVector, _playerVector));
            if (Vector2.Distance(_tentacleVector, _playerVector) < 6f)
            {
                Vector2.MoveTowards(_tentacleVector, _playerVector, 10f);
            }
        }
    }
}
