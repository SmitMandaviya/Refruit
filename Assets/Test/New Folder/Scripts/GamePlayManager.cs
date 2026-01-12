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

    public int pictureSubmittedCount = 0;

    public GameMode gameMode;

    //private Dictionary<InputActionType, KeyCode> keyBindings;

    private void Awake()
    {
        instance = this;
        gameMode = GameMode.Move;

        //keyBindings = new Dictionary<InputActionType, KeyCode>
        //{
        //    { InputActionType.Inspector, KeyCode.Space},
        //    { InputActionType.InspectorInspection, KeyCode.Mouse0},
        //    { InputActionType.Camera, KeyCode.C },
        //    { InputActionType.Submit, KeyCode.F},
        //    { InputActionType.PictureMode, KeyCode.E},
        //};
    }

    private void Update()
    {
        //opens camera if the picture is not on
        if (gameMode == GameMode.Move || gameMode == GameMode.Camera)
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                //if (!Photo.instance.isPictureOn)
                //{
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
                //}
            }
        }
        /// 3 is variable here and submitted picture count will be keep going up when its being submitted in wallimage script
        if (pictureSubmittedCount == 3)
        {
            // Open the gate 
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
    Picture,
    Camera
}

//public enum InputActionType
//{
//    none,
//    PictureMode,
//    Submit,
//    Camera,
//    Inspector,
//    InspectorInspection
//}
