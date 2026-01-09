using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectDetection : MonoBehaviour
{
    private void OnCollisionStay(Collision collision)
    {
        if(GamePlayManager.instance.isCameraOn)
        {
            Debug.Log("Object Detected(Collided) in Picture: " + gameObject.name);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (GamePlayManager.instance.isCameraOn)
        {
            if(Input.GetMouseButton(0))
                Debug.Log("Object Detected(Triggered) in Picture: " + gameObject.name);
        }
    }
}
