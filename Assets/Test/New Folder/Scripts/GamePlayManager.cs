using System;
using System.Collections;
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

    public IsTutorialOn gameTutorial;

    public TutorialText tutorialTxtScpt;

    public bool isTutorialScreenOn = true;

    public DialogueSetting ds = DialogueSetting.None;

    public GameObject controlsImage;

    public GameObject tutorialScreenObj;

    private void Awake()
    {
        instance = this;
        gameMode = GameMode.Move;
        gameTutorial = IsTutorialOn.True;

       

        //Debug.Log("controlsImage: " + controlsImage.activeSelf);

        if(gameTutorial == IsTutorialOn.True)
        {
            tutorialTxtScpt.gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.V))
        {
            controlsImage.SetActive(false);
        }


        Debug.Log("GameMode: " + gameMode.ToString());
        if (gameMode == GameMode.Move || gameMode == GameMode.Camera)
        {
            Debug.Log("Constants.canOpenCameraDuringTutorial: " + Constants.canOpenCameraDuringTutorial);
            if (!Constants.canOpenCameraDuringTutorial) return;
            if (GamePlayManager.instance.isTutorialScreenOn) return;
            if (Input.GetKeyDown(KeyCode.C))
            {
                Debug.Log("Camera On or Off:" + isCameraOn);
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

                    if(!isCameraOn && Constants.isTutorialOn && Constants.canOpenCameraDuringTutorial && GamePlayManager.instance.ds == DialogueSetting.None)
                    {
                        Constants.canOpenCameraDuringTutorial = false;
                    }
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
                tutorialTxtScpt.gameObject.SetActive(true);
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

    public void PlayerCheckingLeftWall() =>
        StartCoroutine(WaitForFewSecondTillPlayerLookedAtLeftWall());
    
    private IEnumerator WaitForFewSecondTillPlayerLookedAtLeftWall()
    {
        tutorialTxtScpt.gameObject.SetActive(false);
        yield return new WaitForSeconds(5f);
        tutorialTxtScpt.gameObject.SetActive(true);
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

public enum IsTutorialOn
{
    None,
    True,
    False
}

public enum DialogueSetting
{
    None,
    Camera,
    Picture,
}