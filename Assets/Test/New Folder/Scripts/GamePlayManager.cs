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

    public GameMode gameMode;

    public GameObject wallSubTxt;

    private void Awake()
    {
        instance = this;
        gameMode = GameMode.Move;
    }

    private void Update()
    {
        if (gameMode == GameMode.Move || gameMode == GameMode.Camera)
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                isCameraOn = !isCameraOn;

                if (isCameraOn)
                {
                    txt_CameraCheck.text = "Camera\nOn";
                    gameMode = GameMode.Camera;
                }
                else
                {
                    txt_CameraCheck.text = "Camera\nOff";
                    gameMode = GameMode.Move;
                }
                CameraLining.SetActive(isCameraOn);
            }
        }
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

public enum GameMode
{
    none,
    Move,
    Inspector,
    Camera,
    Picture
}