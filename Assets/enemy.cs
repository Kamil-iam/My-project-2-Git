using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public player PlayerToAttack;
    public int getPlayerHealth;
    public AudioSource laserShot;
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            PlayerToAttack.getDamage(30);
            laserShot.Play();
            
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            getPlayerHealth = PlayerToAttack.getHealth();
        }
    }
}
