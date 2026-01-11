using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [Header("Player Stats setting")]
    public float maxHealth = 100f;
    public float currentHealth;
    public bool isDead;
    public PlayerUI playerUI;

    

    void Awake()
    {
        isDead = false;
    }
    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
       
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.G) && !isDead)
        {
            TakeDamage();
        }
        if(isDead)
        {
            return;
        }

        if(currentHealth <= 0 && !isDead)
        {
            isDead = true;
            Debug.Log("Player is dead !");
        }

        
    }

    public void TakeDamage()
    {
        if(currentHealth > 0)
        {
            currentHealth -= 25f;
            Debug.Log("Player lost " + currentHealth + " health points !");
        }
        else return;
    }
}
