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
        public bool IsFrozen = false;
             
        private Vector3 nextPosition;
        private Vector3 originalPosition;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            nextPosition = pointB.position;
            originalPosition = transform.position;
        }


        private void Update()
        {
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                transform.position = Vector3.MoveTowards(transform.position, nextPosition, moveSpeed * Time.deltaTime);

                if (transform.position == nextPosition)
                {
                    nextPosition = (nextPosition == pointA.position) ? pointB.position : pointA.position;
                }
            }
          

            if (GameManager.Instance.GetIsFrozen() == true)
            {
                moveSpeed = 0f;
            }
            else
            {
                moveSpeed = 2f;
            }
        }
        public void Reset()
        {
            transform.position = originalPosition;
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
