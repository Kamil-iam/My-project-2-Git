using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TLight : MonoBehaviour
{
    public GameObject RedLight;
    public GameObject YellowLight;
    public GameObject GreenLight;

    public Material MaterialRed;
    public Material MaterialYellow;
    public Material MaterialGreen;

    public int WaitForSeconds { get; private set; }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Random.Range(0,3) == 0)
        {
            RedLight.GetComponent<Renderer>().material = MaterialRed;
            MaterialYellow.color = Color.black;
            MaterialGreen.color = Color.black;
        }
        else if (Random.Range(0,3) == 1){
            YellowLight.GetComponent<Renderer>().material = MaterialYellow;
            MaterialRed.color = Color.white;
            MaterialGreen.color = Color.white;
        }
        else if(Random.Range(0,3) == 2) { 
            GreenLight.GetComponent<Renderer>().material = MaterialGreen;
            MaterialRed.color = Color.white;
            MaterialYellow.color = Color.white;
        }
        
    }
}
