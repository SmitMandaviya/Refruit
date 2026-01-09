using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Photo : MonoBehaviour
{
    [SerializeField] private Image photoArea;
    [SerializeField] private GameObject photoParent;

    private Texture2D photo;
    [SerializeField] private int height;
    [SerializeField] private int width;
    

    bool isActive = false;
    private void Start()
    {
        //height = 800;
        height = Screen.height;
        width = Screen.width;
        //width = 600;
        photo = new Texture2D(width, height, TextureFormat.RGB24, false);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (GamePlayManager.instance.isCameraOn && !photoParent.gameObject.activeSelf)
            {
                Debug.Log("Width: " + width + ", Height: " + height);
                StartCoroutine(TakePhoto());
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (GamePlayManager.instance.isCameraOn) return;

            isActive = !isActive;
            photoParent.gameObject.SetActive(isActive);
        }

       
    }

    private IEnumerator TakePhoto()
    {
        GamePlayManager.instance.CameraLining.SetActive(false);
        yield return new WaitForEndOfFrame();

        Rect regionTORead = new Rect(0, 0, width, height);

        photo.ReadPixels(regionTORead, 0, 0, false);
        photo.Apply();

        GamePlayManager.instance.CameraLining.SetActive(true);
        ShowPhoto();
    }

    private void ShowPhoto()
    {
        Sprite photoSpite = Sprite.Create(photo, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
        photoArea.sprite = photoSpite;
    }
}
