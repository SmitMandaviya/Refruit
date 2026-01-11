using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScanSystem : MonoBehaviour
{
    [SerializeField] private Vector3 startScale = Vector3.one;
    private Vector3 endScale;
    [SerializeField] private float scaleFactor = 10f;
    [SerializeField] private float duration = 20f;
    private float timer = 0f;
    List<GameObject> mainObjectInZone = new  List<GameObject>();
    

    // Start is called before the first frame update
    void Start()
    {
        endScale = startScale * scaleFactor;
    }

    // Update is called once per frame
    void Update()
    {
        if(timer < duration)
        {
            timer += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, endScale, timer / duration);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider col)
    {
        
        if(col.CompareTag("Main_Objects"))
        {
            if(!mainObjectInZone.Contains(col.gameObject))
                mainObjectInZone.Add(col.gameObject);
        }

        foreach(GameObject go in mainObjectInZone)
        {
            ImportantObject imp = go.GetComponent<ImportantObject>();
            if (imp != null)
            {
                imp.ObjectDetected();
            }
        }
    }
}
