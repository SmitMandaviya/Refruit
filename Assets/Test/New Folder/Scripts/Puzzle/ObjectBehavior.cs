using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectBehavior : MonoBehaviour
{
    public FruitCondition condition;
    public FruitsIdentity fruit;

    //Give's photo behavior
    public void GivePictureBehavior()
    {
        Photo.instance.fruitCondition = condition;
        Photo.instance.fruitIdentity = fruit;

        Debug.Log("Photo Behavior got assigned");
    }
}
