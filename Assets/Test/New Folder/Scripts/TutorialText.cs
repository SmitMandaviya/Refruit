using System.Collections;
using System.Collections.Generic;
using System.Net.Mail;
using System.Runtime.InteropServices;
using TMPro;
using Unity.Jobs;
using UnityEngine;

public class TutorialText : MonoBehaviour
{
    [SerializeField] private TMP_Text clickToContinueText;
    [SerializeField] private TMP_Text dialogueText;
    private List<string> txt;
    private int count = 0;
    private bool cont = false;
    private Coroutine continuetine;

    private Coroutine typingRoutine;
    private bool isTyping = false;
    private bool canContinue = false;

    private void Awake()
    {
        //Dialogues();
        count = 0;
        clickToContinueText.SetText("Click anywhere to continue");
        SetTutorialOn(true);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!canContinue) return; // istyping true
            //RunDiaglogue();
            StartTutorailDialogue();
        }
    }

    private void OnEnable()
    {
        GamePlayManager.instance.isTutorialScreenOn = true;
      
        //ShowDialogue();
        StartTutorailDialogue();
        
    }

    private void OnDisable()
    {
        GamePlayManager.instance.isTutorialScreenOn = false;
        //if (continuetine != null)
        //{
        //    StopCoroutine(continuetine);
        //    continuetine = null;
        //}
    }

    public void StartTutorailDialogue()
    {
        WaitForDialogue();
    }

    public void WaitForDialogue()
    {

        // Game starts first one triggers trhough enable 
        if(count == 0)
        {
            string dg = "Hello, welcome to refruit the fruit edition! dont mind the tomato in the oven..... " +
            "well, you will know when you see it...";
            StartCoroutine(TypeDialogue(dg));
            GamePlayManager.instance.controlsImage.SetActive(false);
            count++;
        }

        //2nd dialogue in the game just normal one 
        else if(count == 1)
        {
            string dg = "Okay lets begin the tutorial... its better not to skip the text....";
            StartCoroutine(TypeDialogue(dg));
            count++;
        }

        // simple dialogue again asking for player to look at the left to see picture
        else if (count == 2)
        {
            string dg = "Look at the empty painting on the left side wall....its for the puzzle submit the photo of what it is asking for " +
            "remember its meant to be puzzzzllleeee."; 
            StartCoroutine(TypeDialogue(dg));
            count++;
        }

        //giving player few seconds to checkout wall image and so
        else if(count == 3)
        {
            //give few seconds for player to look
            count++;
            GamePlayManager.instance.PlayerCheckingLeftWall();
        }

        //giving player instruction related to camera and its frame
        else if(count == 4)
        {
            string dg = "now roam around the house and press 'C' to open and left click to take picture of the fruit " +
            "when the camera is on... make sure the camera frame on the middle pointing properly on the fruit and " +
            "you are close enough to the fruit [not too far]..."; // 3 cont
            StartCoroutine(TypeDialogue(dg));
            count++;
        }

        //making player go take picture of something first
        else if(count == 5)
        {
            count++;
            Constants.canOpenCameraDuringTutorial = true;
            GamePlayManager.instance.ds = DialogueSetting.Camera;
            transform.gameObject.SetActive(false);
        }
        //after player takes picture asking them to close the camera and open picture 
        else if(count == 6)
        {
            Constants.canOpenPictureDuringTutorail = true;
            string dg = "Now you took the picture... close the camera by pressing the C again and " +
                "to see the picture you took press 'E'"; // 4 pause
            StartCoroutine(TypeDialogue(dg));
            count++;
        }

        else if (count == 7)
        {
            count++;
            GamePlayManager.instance.ds = DialogueSetting.Picture;
            transform.gameObject.SetActive(false);
        }

        //asking player to close the picture by pressing e again 
        else if(count == 8)
        {
            string dg = "you can press 'E' again to put it back";
            StartCoroutine(TypeDialogue(dg));
            count++;
        }

        //normal dialogue telling playing to go near painting
        else if(count == 9)
        {
            string dg = "Now go near the painting";
            StartCoroutine(TypeDialogue(dg));
            count++;
        }
        //normal dialogue giving player info about painting and how to submit
        else if(count == 10)
        {
            string dg = "A popup will appear whenver you are near the painting when you press 'F' during this time you can " +
            "submit your currently holding picture"; // 7 pause
            StartCoroutine(TypeDialogue(dg));
            count++;
        }

        else if(count == 11)
        {
            count++;
            transform.gameObject.SetActive(false);
        }

        //end of the tutorial line and turning off tutorialmode
        else if(count == 12)
        {
            string dg = "Great Job! you can now move to the next level Best of Luck!..."; // 8 pause & end
            StartCoroutine(TypeDialogue(dg));
            count++;
        }

        else if (count == 13)
        {
            GamePlayManager.instance.controlsImage.SetActive(true);
            SetTutorialOn(false);
            transform.gameObject.SetActive(false);
        }

    }

    private IEnumerator TypeDialogue(string dialogue)
    {
        isTyping = true;
        canContinue = false;

        clickToContinueText.transform.gameObject.SetActive(false);

        dialogueText.SetText("");

        foreach (char letter in dialogue)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.02f);
        }

        clickToContinueText.transform.gameObject.SetActive(true);
        isTyping = false;
        canContinue = true;
    }

    

    private void Dialogues()
    {
        txt = new List<string>()
        {
            "Hello, welcome to refruit the fruit edition! dont mind the tomato in the oven..... " +
            "well, you will know when you see it...", // 0 cont

            "Okay lets begin the tutorial... its better not to skip the text....", // 1 cont

            "Look at the empty painting on the left side wall....its for the puzzle submit the photo of what it is asking for " +
            "remember its meant to be puzzzzllleeee.", // give few seconds for player to look  ( 2 ) quickpause

            "now roam around the house and press 'C' to open or close the camera and left click to take picture of the fruit " +
            "when the camera is on... make sure the camera frame on the middle pointing properly on the fruit and " +
            "you are close enough to the fruit [not too far]...", // 3 cont

            "Now you took the picture... to see the picture press 'E' to check the picture", // 4 pause

            "you can press 'E' again to put it back", // 5 pause

            "Now go near the painting", // 6 pause

            "A popup will appear whenver you are near the painting when you press 'F' during this time you can " + 
            "submit your currently holding picture", // 7 pause

            "Great Job! you can now move to the next level Best of Luck!..." // 8 pause & end
        };
    }

    public void SetTutorialOn(bool flag)
    {
        Constants.isTutorialOn = flag;
        Constants.canOpenCameraDuringTutorial = !flag;
        Constants.canOpenPictureDuringTutorail = !flag;
        Constants.canDoInspectionDuringTutorail = !flag;
    }

    private void RunDiaglogue()
    {
        if (isTyping)
        {
            StopCoroutine(typingRoutine);
            dialogueText.SetText(txt[count]);

            isTyping = false;
            canContinue = true;
        }
        else if (canContinue)
        {
            // count == 2 => gameplaymanager function that will turn off this for few second and turn it back
            // on with next dialogue in the line which means count ++

            if (count == 1 || count == 2)
            {
                ShowDialogue();
            }
            else if (count == 3)
            {
                //Player is looking at left side
                //GamePlayManager Pause
                GamePlayManager.instance.PlayerCheckingLeftWall();
            }
            else if (count == 4)
            {
                gameObject.SetActive(false);
            }
        }
    }

    public void ShowDialogue()
    {
        GetTheDialogue();
        count++;
    }

    public void GetTheDialogue()
    {
        typingRoutine = StartCoroutine(TypeDialogue(txt[count]));
    }

   
}

// 0 game start on enable 0th dialogue call  0->1 // Hello
// click 1 st dialogue show 1 ->2  // Okay lets begin
// click 2nd dialogue show 2 -> 3 // Look at empty picture one 
// click check 3 -> pause 2 second open show 3rd dialogue 3 -> 4 switch 


// start 0 show count 1 
// click 1 show count 2 
// click pause count 3 show 3 -> 4 
