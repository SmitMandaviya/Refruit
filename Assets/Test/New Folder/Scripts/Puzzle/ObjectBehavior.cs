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
        //if(condition == FruitCondition.Good)
        //{
            Photo.instance.fruitCondition = condition;
            Photo.instance.fruitIdentity = fruit;
        //}
        //else
        //{
        //    //Fire function where player hp is being deducted

        //    //Debug.Log("Bad condition fruit deduct hp");
        //}
    }
}
