using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LadderInspect : MonoBehaviour
{
    private bool isOnGround = false;
    [SerializeField] private Vector3 groundPos;
    [SerializeField] private Vector3 TopPos;

    private void Start()
    {
        Debug.Log("Position: " + transform.position);
    }
}
