using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WallImage : MonoBehaviour
{
    [SerializeField] private Image wallImage;
    private Sprite source;

    [SerializeField] private FruitsIdentity identity;

    private bool isPlayerInside = false;

    [SerializeField] private TMP_Text imageFruitText;


    private void Start()
    {
        //imageFruitText.text = identity.ToString();
    }

    private void Update()
    {
        if (!isPlayerInside) return;

        //Submission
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
                }
                else // Food was bad so remove players hp 
                {
                    if (Photo.instance.fruitCondition == FruitCondition.none)
                    {
                        //Do nothing
                        Debug.Log("Fruit condition was none");
                    }
                    else
                    {
                        Debug.Log("HP");
                        RemoveHpOfPlayer(); // Deduct Hp
                    }
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            isPlayerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
        }
    }

    //Setting picture on the wall
    private void TakePicutreFromPlayer()
    {
        Debug.Log("Picture is Set");

        Sprite source = UIManager.instance.photoArea.sprite;

        wallImage.sprite = CreateSprite(source);
        UIManager.instance.photoArea.sprite = null;
        Photo.instance.ResetPhotoBehavior();
        GamePlayManager.instance.pictureSubmittedCount++;
    }

    private Sprite CreateSprite(Sprite sp)
    {
        return Sprite.Create(sp.texture, sp.rect, new Vector2(0.5f, 0.5f), sp.pixelsPerUnit);
    }

    private void RemoveHpOfPlayer()
    {
        Debug.Log("Hp Deducted");
    }

    private void WrongFruitLessHpLoss()
    {
        Debug.Log("wrong fruit remove small amount of hp");
    }
}
