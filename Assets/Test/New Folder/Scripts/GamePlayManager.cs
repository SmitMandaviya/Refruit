using System;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayManager : MonoBehaviour
{
    public GameObject Player;
    [HideInInspector] public bool isCameraOn = false;
    [SerializeField] private Text txt_CameraCheck;

    [SerializeField] public GameObject CameraLining;
    public PlayerUI playerUI;

    public static GamePlayManager instance;

    public Action CameraPictureWasTaken;

    public int pictureSubmittedCount = 0;

    [HideInInspector] public bool isTutorialOn = true;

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
                playerUI.playerBaseUI.SetActive(!isCameraOn);
            }
        }


        /// 3 is variable here and submitted picture count will be keep going up when its being submitted in wallimage script
        //if (pictureSubmittedCount == 3) 
        //{
        //    // Open the gate 
        //}
    }

    private bool isTutorialStageComplete = false;
    public void CheckPictureSubmission()
    {

        if (!isTutorialStageComplete)
        {
            if (pictureSubmittedCount == 1)
            {
                isTutorialStageComplete = true;
                AnimationManager.instance.SmallDoorOpen();

                //Change offset to mainlevel
            }
        }
        else
        {
            if (pictureSubmittedCount == 4)
            {
                AnimationManager.instance.BigDoorOpen();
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
    Banana,
    Coconut,
    GreenApple,
    RedApple,
    Orange,
    Pear,
    Tomato,
    Watermelon
}
