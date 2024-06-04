using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WaWaWW
{
    public class Checkpoint : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        public void Entered()
        {
            
        }

        public void Respawn(Transform playerTransform)
        {
            playerTransform.position = transform.position;
        }
    }
}
