using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class Photo : MonoBehaviour
{
    public static Photo instance;

    [SerializeField] private GameObject photoParent;

    private Texture2D photo;
    [SerializeField] private int height;
    [SerializeField] private int width;
    [HideInInspector] public bool isPictureOn = false;


    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        //height = 800;
        height = Screen.height;
        width = Screen.width;
        //width = 600;
        photo = new Texture2D(width, height, TextureFormat.RGB24, false);

        isPictureOn = false;
    }

    private void Update()
    {

        //Left click to take the picture 
        if (Input.GetMouseButtonDown(0))
        {
            if (GamePlayManager.instance.isCameraOn && !photoParent.gameObject.activeSelf)
            {
                //Debug.Log("Width: " + width + ", Height: " + height);
                StartCoroutine(TakePhoto());
            }
        }

        //E to open the picture if camera isnt on
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (GamePlayManager.instance.isCameraOn) return;

            isPictureOn = !isPictureOn;
            photoParent.gameObject.SetActive(isPictureOn);
        }

       
    }

    //Takes the photo 
    private IEnumerator TakePhoto()
    {
        GamePlayManager.instance.CameraLining.SetActive(false);

        //requries atleast one frame to process it
        yield return new WaitForEndOfFrame();

        Rect regionTORead = new Rect(0, 0, width, height);

        photo.ReadPixels(regionTORead, 0, 0, false);
        photo.Apply();

        GamePlayManager.instance.CameraLining.SetActive(true);
        ShowPhoto();
    }

    //put the captured texture/sprite into the empty image 
    private void ShowPhoto()
    {
        Sprite photoSpite = Sprite.Create(photo, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
        UIManager.instance.photoArea.sprite = photoSpite;
    }
}
