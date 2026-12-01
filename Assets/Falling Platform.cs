using Unity.VisualScripting;
using UnityEngine;

namespace PlatformerStarter
{
    public class FallingPlatform : MonoBehaviour
    {
        public Transform pointA;
        public Transform pointB;
        public float moveSpeed = 2f;
        public bool IsFrozen = false;

        private Vector3 nextPosition;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            nextPosition = pointB.position;
        }

        // Update is called once per frame
        void Update()
        {
            transform.position = Vector3.MoveTowards(transform.position, nextPosition, moveSpeed * Time.deltaTime);

            if (transform.position == nextPosition)
            {
                transform.position = pointA.position;
            }

            if (GameManager.Instance.GetIsFrozen() == true)
            {
                moveSpeed = 0f;
            }
           else
            {
                moveSpeed = 20f;
            }


        }

    }
}
