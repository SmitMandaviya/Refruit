using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WallImage : MonoBehaviour
{
    [SerializeField] private Image wallImage;

    //if player is in submmited near area box then they can press button and submit the image 
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                Debug.Log("F was pressed");
                TakePicutreFromPlayer();
            }
        }
    }

    //Setting picture on the wall
    private void TakePicutreFromPlayer()
    {

        Debug.Log("Picture is Set");
        wallImage.sprite = UIManager.instance.photoArea.sprite;
        UIManager.instance.photoArea.sprite = null;
        Debug.Log("Picture is Set");
    }
}
