using System.Collections;
using UnityEngine;

namespace Qy.Utility
{
    public class GPS //: MonoBehaviour
    {

        static private float m_Latitude = 0;    //经度
        static private float m_Longitude = 0;   //纬度

        private void Awake()
        {
            IEnumeratorTool.StartCoroutine(Start());
        }

        public IEnumerator Start()
        {
            // First, check if user has location service enabled  
            if (!Input.location.isEnabledByUser)
                yield break;

            // Start service before querying location  
            Input.location.Start();

            // Wait until service initializes  
            int maxWait = 20;
            while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
            {
                yield return new WaitForSeconds(1);
                maxWait--;
            }

            // Service didn't initialize in 20 seconds  
            if (maxWait < 1)
            {
                //Clog.log("Get location Timed out");
                yield break;
            }

            // Connection has failed  
            if (Input.location.status == LocationServiceStatus.Failed)
            {
                //Clog.log("Unable to determine device location");
                yield break;
            }
            else
            {
                // Access granted and location value could be retrieved
                m_Latitude = Input.location.lastData.latitude;
                m_Longitude = Input.location.lastData.longitude;
                //Clog.log("Location: " + Input.location.lastData.latitude + " " + Input.location.lastData.longitude + " " + Input.location.lastData.altitude + " " + Input.location.lastData.horizontalAccuracy + " " + Input.location.lastData.timestamp);
            }

            // Stop service if there is no need to query location updates continuously  
            Input.location.Stop();
        }


        //获取经度
        static public float GetLatitude()
        {
            return m_Latitude;
        }

        //获取纬度
        static public float GetLongitude()
        {
            return m_Longitude;
        }
    }
}