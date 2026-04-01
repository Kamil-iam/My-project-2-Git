using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class transformTest1 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        foreach (Transform child in transform)
        {
            child.position += Vector3.forward * 5.0f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //transform.parent;
    }
}
