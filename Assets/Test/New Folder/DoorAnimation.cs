using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorAnimation : MonoBehaviour
{
    [SerializeField] private Animation bigDoorAnimation;
    [SerializeField] private Animation smallDoorAnimation;

    private static DoorAnimation instance;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.K))
        {
            OpenBigDoor();
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            OpenSmallDoor();
        }
    }


    private void Awake()
    {
        instance = this;
    }

    void OpenBigDoor()
    {
        bigDoorAnimation.Play();
    }

    void OpenSmallDoor()
    {
        smallDoorAnimation.Play();
    }
}
