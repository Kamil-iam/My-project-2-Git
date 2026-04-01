using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Creator : MonoBehaviour
{
    public GameObject BoxPrefab;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            GameObject newBoxPrefab = Instantiate(BoxPrefab, transform.position, transform.rotation, transform);
            //newBoxPrefab.transform.localPosition= transform.position;
            newBoxPrefab.transform.localScale = Vector3.one * Random.Range(1, 5);
        }
    }
}
