using System;
using Cinemachine;
using UnityEngine;

namespace Character.Player
{
    public class Aiming : MonoBehaviour
    {
        public LayerMask interactLayer;

        private Camera mainCam;

        private void Start()
        {
            mainCam = Camera.main;
        }

        private void Update()
        {
            if (mainCam == false) mainCam = Camera.main;
            
            Ray ray = new Ray(mainCam.transform.position, mainCam.transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, 100, interactLayer))
            {
                transform.position = hit.point;
            }
            else
            {
                transform.position = ray.origin + (ray.direction * 100);
            }
        }
    }
}
