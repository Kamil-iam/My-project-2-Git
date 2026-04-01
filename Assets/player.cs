using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
    public int Health;
    public string HealthStr;
    
    public void getDamage(int damage)
    {
        Health -= damage;
        HealthStr = Health.ToString();
    }

    public int getHealth()
    {
        return Health;
    }

    public string getHealthStr()
    {
        return HealthStr;
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
