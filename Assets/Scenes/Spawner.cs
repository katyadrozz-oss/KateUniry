using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject CoinPrefab;
    public GameObject XPPrefab;
    public GameObject HealthPrefab;
    public GameObject CristalPrefab;

    public Transform spawner1;
    public Transform spawner2;
    public Transform spawner3;
    public Transform spawner4;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Instantiate(CoinPrefab, spawner1.position, Quaternion.identity);
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            Instantiate(XPPrefab, spawner2.position, Quaternion.identity);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            Instantiate(HealthPrefab, spawner3.position, Quaternion.identity);
        }
        if (Input.GetKeyDown(KeyCode.V))
        {
            Instantiate(CristalPrefab, spawner4.position, Quaternion.Euler(0,0, -45));
        }
        
    }
}
