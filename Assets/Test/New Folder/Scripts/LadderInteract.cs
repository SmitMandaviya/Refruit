using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LadderInteract : MonoBehaviour
{
    [SerializeField] private Vector3 groundPos;
    [SerializeField] private Vector3 topPos;
    [SerializeField] private bool isOnGround;

    private void Start()
    {
        Debug.Log("normal pos: " + transform.position);
        //Debug.Log("local pos: " + transform.localPosition);
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player is here");
            if(Input.GetKeyDown(KeyCode.G))
            {
                Debug.Log("G is being Pressed");
                TakeLadder(other.transform);
            }
        }
    }

    private void TakeLadder(Transform player)
    {
        if(isOnGround)
        {
            player.position = topPos;
        }
        else
        {
            player.position = groundPos;
        }
    }
}
