using System.Diagnostics.Contracts;
using TMPro;
using UnityEngine;
using UnityEngine.Networking.Types;
using UnityEngine.UI;

public class WallImage : MonoBehaviour
{
    [SerializeField] private Image wallImage;
    private Sprite source;

    [SerializeField] private FruitsIdentity identity;

    private bool isPlayerInside = false;

    [SerializeField] private TMP_Text imageFruitText;


    //if player is in submmited near area box then they can press button and submit the image 

    #region old trigger method
    //private void OnTriggerStay(Collider other)
    //{
    //    if (other.gameObject.tag == "Player")
    //    {
    //        if (Input.GetKeyDown(KeyCode.F))
    //        {
    //            Debug.Log("F was Pressed");

    //            //Check if the current photo is good or bad 
    //            if(Photo.instance.fruitCondition == FruitCondition.Good)
    //            {
    //                if(Photo.instance.fruitIdentity == identity)
    //                {
    //                    TakePicutreFromPlayer();
    //                }
    //                else
    //                {
    //                    //Fruit was good but identity was wrong so do nothing 
    //                    //Rejected (Some type of reaction) 
    //                    WrongFruitLessHpLoss();
    //                }    
    //            }
    //            else // Food was bad so remove players hp 
    //            {
    //                if (Photo.instance.fruitCondition == FruitCondition.none)
    //                {
    //                    //Do nothing
    //                    Debug.Log("Fruit condition was none");
    //                }
    //                else
    //                {
    //                    Debug.Log("HP");
    //                    RemoveHpOfPlayer(); // Deduct Hp
    //                }
    //            }
    //        }
    //    }
    //}

    #endregion

    private void Start()
    {
        imageFruitText.text = identity.ToString();
    }

    private void Update()
    {
        if (!isPlayerInside) return;

        if (GamePlayManager.instance.isTutorialScreenOn) return;


        if (GamePlayManager.instance.gameMode == GameMode.Move || GamePlayManager.instance.gameMode == GameMode.Picture)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                if (Photo.instance.fruitCondition == FruitCondition.Good)
                {
                    if (Photo.instance.fruitIdentity == identity)
                    {
                        TakePicutreFromPlayer();
                    }
                    else
                    {
                        //Fruit was good but identity was wrong so do nothing 
                        //Rejected (Some type of reaction) 
                        WrongFruitLessHpLoss();
                    }
                    if (!Constants.canOpenCameraDuringTutorial && !Constants.canOpenPictureDuringTutorail)
                    {
                        Constants.canOpenCameraDuringTutorial = true;
                        Constants.canOpenPictureDuringTutorail = true;
                    }
                }
                else // Food was bad so remove players hp 
                {
                    if (Photo.instance.fruitCondition == FruitCondition.none)
                    {
                        //Do nothing
                        Debug.Log("Fruit condition was none");

                        if (!Constants.canOpenCameraDuringTutorial && !Constants.canOpenPictureDuringTutorail)
                        {
                            Constants.canOpenCameraDuringTutorial = true;
                            Constants.canOpenPictureDuringTutorail = true;
                        }
                    }
                    else
                    {
                        Debug.Log("HP");
                        RemoveHpOfPlayer(); // Deduct Hp

                        if (!Constants.canOpenCameraDuringTutorial && !Constants.canOpenPictureDuringTutorail)
                        {
                            Constants.canOpenCameraDuringTutorial = true;
                            Constants.canOpenPictureDuringTutorail = true;
                        }
                    }
                }

                
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
            WallText();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
            WallText();
        }
    }

    //Setting picture on the wall
    private void TakePicutreFromPlayer()
    {
        Debug.Log("Picture is Set");

        Sprite source = UIManager.instance.photoArea.sprite;

        wallImage.sprite = CreateSprite(source);
        wallImage.transform.GetChild(0).gameObject.SetActive(false);
        UIManager.instance.photoArea.sprite = null;
        Photo.instance.ResetPhotoBehavior();
        GamePlayManager.instance.pictureSubmittedCount++;
        GamePlayManager.instance.CheckPictureSubmission();
    }

    private Sprite CreateSprite(Sprite sp)
    {
        return Sprite.Create(sp.texture, sp.rect, new Vector2(0.5f, 0.5f), sp.pixelsPerUnit);
    }

    private void RemoveHpOfPlayer()
    {
        Debug.Log("Hp Deducted");
        //PlayerStats.instace.TakeDamage()
    }

    private void WrongFruitLessHpLoss()
    {
        Debug.Log("wrong fruit remove small amount of hp");
        PlayerStats.instace.TakeDamage(25);
    }

    private void WallText()
    {
        GamePlayManager.instance.wallSubTxt.SetActive(isPlayerInside);
    }
}
