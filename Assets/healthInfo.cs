using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class healthInfo : MonoBehaviour
{
    public player PlayerHealthInfo;
    public string healthPlayer;
    string healthPlayerString;
    void Start()
    {
        
    }

    void Update()
    {
        healthPlayerString = PlayerHealthInfo.getHealthStr();
        GetComponent<TMP_Text>().text = healthPlayerString;
        if (PlayerHealthInfo.getHealth() < 0)
        {
            GetComponent<TMP_Text>().text = "Потрачено";
        }
        
    }
}
