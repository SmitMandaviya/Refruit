using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayManager : MonoBehaviour
{
    [HideInInspector] public bool isCameraOn = false;
    [SerializeField] private Text txt_CameraCheck;

    [SerializeField] public GameObject CameraLining;

    public static GamePlayManager instance;
    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            isCameraOn = !isCameraOn;
            
            if(isCameraOn)
            {
                txt_CameraCheck .text= "Camera\nOn";
            }
            else
            {
                txt_CameraCheck.text = "Camera\nOff";
            }

            CameraLining.SetActive(isCameraOn);   
        }

       
    }
}
