using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Photo : MonoBehaviour
{
    public static Photo instance;

    [SerializeField] private GameObject photoParent;
    public AudioSource cameraAudioSource;

    private Texture2D photo;
    [SerializeField] private int height;
    [SerializeField] private int width;
    [HideInInspector] public bool isPictureOn = false;

    public FruitCondition fruitCondition;
    public FruitsIdentity fruitIdentity;

    [SerializeField] private List<GameObject> listOfObjectTODisable = new List<GameObject>();

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        height = Screen.height;
        width = Screen.width;
        //height = 1000;
        //width = 1000;
        photo = new Texture2D(width, height, TextureFormat.RGB24, false);

        isPictureOn = false;
    }

    private void Update()
    {

        //Left click to take the picture 
        if (GamePlayManager.instance.gameMode == GameMode.Camera)
        {
            if (GamePlayManager.instance.isTutorialScreenOn) return;
            if (Input.GetMouseButtonDown(0))
            {
                //if (GamePlayManager.instance.isCameraOn && !photoParent.gameObject.activeSelf)
                //{
                //Debug.Log("Width: " + width + ", Height: " + height);

                StartCoroutine(TakePhoto());
                cameraAudioSource.Play();
                GamePlayManager.instance.CameraPictureWasTaken?.Invoke();


                //Debug.Log("isTutorailOn: " + Constants.isTutorialOn);
                if (Constants.isTutorialOn)
                {
                    //Debug.Log("GamePlayManager.instance.ds: " + GamePlayManager.instance.ds);
                    if (GamePlayManager.instance.ds != DialogueSetting.Camera) return;
                    GamePlayManager.instance.tutorialScreenObj.SetActive(true);
                    GamePlayManager.instance.ds = DialogueSetting.None;
                    //Debug.Log("DidntReturned");
                }
                //}
            }
        }

        //E to open the picture if camera isnt on
        if (GamePlayManager.instance.gameMode == GameMode.Move || GamePlayManager.instance.gameMode == GameMode.Picture)
        {
            if (!Constants.canOpenPictureDuringTutorail) return;
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (GamePlayManager.instance.isCameraOn) return;
                if (GamePlayManager.instance.isTutorialScreenOn) return;

                isPictureOn = !isPictureOn;
                photoParent.gameObject.SetActive(isPictureOn);
                if (isPictureOn)
                {
                    GamePlayManager.instance.gameMode = GameMode.Picture;

                    if (Constants.isTutorialOn)
                    {
                        if (GamePlayManager.instance.ds != DialogueSetting.Picture) return;
                        GamePlayManager.instance.tutorialTxtScpt.gameObject.SetActive(true);
                        GamePlayManager.instance.ds = DialogueSetting.None;
                    }
                }
                else
                {
                    GamePlayManager.instance.gameMode = GameMode.Move;
                }
            }
        }
    }

    //Takes the photo 
    private IEnumerator TakePhoto()
    {
        //GamePlayManager.instance.CameraLining.SetActive(false);

        SetObject(false);

        //requries atleast one frame to process it
        yield return new WaitForEndOfFrame();

        Texture2D newPhoto = new Texture2D(width, height, TextureFormat.RGB24, false);

        Rect regionTORead = new Rect(0, 0, width, height);

        newPhoto.ReadPixels(regionTORead, 0, 0, false);
        newPhoto.Apply();

        yield return new WaitForSeconds(0.5f);
        //GamePlayManager.instance.CameraLining.SetActive(true);
        SetObject(true);

        //if the photo was of bad fruit dont put it in showphoto
        CheckPicture(newPhoto);
        //ShowPhoto(newPhoto);
    }

    //put the captured texture/sprite into the empty image 
    private void ShowPhoto(Texture2D texture)
    {
        Sprite photoSpite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
        UIManager.instance.photoArea.sprite = photoSpite;
    }

    public void ResetPhotoBehavior()
    {
        fruitCondition = FruitCondition.none;
        fruitIdentity = FruitsIdentity.none;
    }

    // if we dont want bad fruit picture to be in the photo we gonna use this function instead of in photo behavior
    private void CheckPicture(Texture2D newphoto)
    {
        if (fruitCondition == FruitCondition.Good)
        {
            ShowPhoto(newphoto);
        }
        else if (fruitCondition == FruitCondition.Bad)
        {
            ResetPhotoBehavior();
            PlayerStats.instace.TakeDamage(50);
            //Deduct Players hp
        }
        else
        {
            ShowPhoto(newphoto);
            //nothing
        }
    }

    private void SetObject(bool flag)
    {
        foreach (GameObject obj in listOfObjectTODisable)
        {
            obj.SetActive(flag);
        }
    }
}
