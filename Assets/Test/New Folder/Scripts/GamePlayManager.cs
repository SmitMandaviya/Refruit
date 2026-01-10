using System;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayManager : MonoBehaviour
{
    public GameObject Player;
    [HideInInspector] public bool isCameraOn = false;
    [SerializeField] private Text txt_CameraCheck;

    [SerializeField] public GameObject CameraLining;

    public static GamePlayManager instance;

    public Action CameraPictureWasTaken;

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        //opens camera if the picture is not on
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (!Photo.instance.isPictureOn)
            {

                isCameraOn = !isCameraOn;

                if (isCameraOn)
                {
                    txt_CameraCheck.text = "Camera\nOn";
                }
                else
                {
                    txt_CameraCheck.text = "Camera\nOff";
                }

                CameraLining.SetActive(isCameraOn);
            }
        }
    }
}

public enum FruitCondition
{
    none,
    Good,
    Bad
}

public enum FruitsIdentity
{
    none,
    Apple,
    Pineapple,
    Watermelon,
    Mango,
    Orange,
    Banana
}
