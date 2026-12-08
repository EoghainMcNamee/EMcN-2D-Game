using UnityEngine;
namespace PlatformerStarter
{
    public class TimeStopVignette : MonoBehaviour
    {
        public float Intensity = 1f;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (GameManager.Instance.GetIsFrozen() == true)
            {
                Intensity = 0f;
            }
            else
            {
                Intensity = 1f;
            }
        }
    }
}