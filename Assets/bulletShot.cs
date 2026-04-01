using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bulletShot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public AudioSource shotSound;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            gunShotFunc();
        }
        if (Input.GetKeyDown(KeyCode.D)) {
            twiceShot();
        }
        //GameObject newBulletPrefab = Instantiate(bulletPrefab, transform.forward);
        //bulletPrefab.transform.position = transform.forward * transform.forward.ve;
        
    }
    private void gunShotFunc()
    {
        GameObject newBulletPrefab = Instantiate(bulletPrefab, transform.position, transform.rotation, transform); //создание пули
        newBulletPrefab.GetComponent<Rigidbody>().velocity += transform.forward * 10f; //задание ей скорости
        shotSound.pitch = Random.Range(1, 1.2f); //
        shotSound.Play();
    }
    private void twiceShot()
    {
        for (int i = 0; i < 2; i++)
        {
            gunShotFunc();
        }
                
    }
}
