using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeGreenTransform : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float coordX = transform.position.x;
        float coordY = transform.position.y;
        float coordZ = transform.position.z;
        Debug.Log(coordX + " " + coordY + " " + coordZ);
        Debug.Log(coordZ);
        Debug.Log(transform.forward);

    }
}
