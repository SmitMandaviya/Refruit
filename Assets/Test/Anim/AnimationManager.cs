using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    [SerializeField] private Animator smallDoorAnim;
    [SerializeField] private Animator bigDoorAnim;

    public static AnimationManager instance;

    private void Awake()
    {
        instance = this;
    }

    public void SmallDoorOpen()
    {
        smallDoorAnim.SetBool("playAnim", true);
    }
    public void BigDoorOpen()
    {
        bigDoorAnim.SetBool("playAnim", true);
    }

}
