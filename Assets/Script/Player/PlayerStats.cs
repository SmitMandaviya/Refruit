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

    public static PlayerStats instace;

    [SerializeField] private List<GameObject> objectToTurnOffWhenPlayisDead = new List<GameObject>();

    void Awake()
    {
        instace = this;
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
            TakeDamage(25);
        }
        if(isDead)
        {
            return;
        }

        if(currentHealth <= 0 && !isDead)
        {
            isDead = true;
            SetObjectOff();
            GamePlayManager.instance.gameMode = GameMode.none;
            Debug.Log("Player is dead !");
        }

        
    }

    public void TakeDamage(int damage)
    {
        if(currentHealth > 0)
        {
            currentHealth -= damage;
            Debug.Log("Player lost " + currentHealth + " health points !");
        }
        else return;
    }

    private void SetObjectOff()
    {
        foreach(var value in objectToTurnOffWhenPlayisDead)
        {
            value.SetActive(false);
        }
    }    
}
