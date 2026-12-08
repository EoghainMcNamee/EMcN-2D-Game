using System.Transactions;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;


namespace PlatformerStarter
{
    public class TimeStopVignette : MonoBehaviour
    {
        public float Intensity;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        // get volume reference
        Vignette vt;
        [SerializeField] private Volume volume;


        void Start()
        {;
            if (volume == null) volume = GetComponent<Volume>();
            volume.profile.TryGet(out vt);
        }

        // Update is called once per frame
        void Update()
        {
            vt.intensity.value = Intensity;

            if (GameManager.Instance.GetIsFrozen() == true)
            {
                vt.intensity.Override(1f);

     
            }
            else
            {
                vt.intensity.Override(0f);
                
            }
            
           
        }
    }
}