using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace WaWaWW
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] Camera mainCamera;
        [SerializeField] GameObject playerCharacter;
        [SerializeField] float _speed = 1.3f;
        private float journeyLength;

        void Update()
        {

            Vector3 playerPosition = new Vector3(playerCharacter.transform.position.x, playerCharacter.transform.position.y, -10);
            journeyLength = Vector2.Distance(mainCamera.gameObject.transform.position, playerCharacter.transform.position);
            if (journeyLength > .2)
            {
                float _cameraSpeed = _speed * Mathf.Pow(journeyLength, 2f);
                var step = _cameraSpeed * Time.deltaTime;
                transform.position = Vector3.MoveTowards(transform.position, playerPosition, step);
            }  
                
        }
        
        
    }
}
