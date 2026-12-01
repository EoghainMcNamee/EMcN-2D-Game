using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

namespace PlatformerStarter
{
    public class MovingPlatform2 : MonoBehaviour
    {
        public Transform pointA;
        public Transform pointB;
        public float moveSpeed = 0f;

        private Vector3 nextPosition;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            nextPosition = pointB.position;
        }


        private void Update()
        {
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                // moveSpeed == 2f;
                Debug.Log("player on platform");
                transform.position = Vector3.MoveTowards(transform.position, nextPosition, moveSpeed * Time.deltaTime);

                if (transform.position == nextPosition)
                {
                    nextPosition = (nextPosition == pointA.position) ? pointB.position : pointA.position;

                }
            }
        }






        /*      private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            moveSpeed == 2f;
        }
    }
            //transform.position = Vector3.MoveTowards(transform.position, nextPosition, moveSpeed * Time.deltaTime);*/
    }
}
