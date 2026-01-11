using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImportantObject : MonoBehaviour
{
    Material matNormal;
    [SerializeField] Material matFinded;

    Renderer rend;
    bool isDetected = false;
    // Start is called before the first frame update
    void Start()
    {
        rend = GetComponent<Renderer>(); 
        matNormal = rend.sharedMaterial;
          
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ObjectDetected()
    {
        isDetected = true;
        if(isDetected)
            rend.sharedMaterial = matFinded;
    }
}
