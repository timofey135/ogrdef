using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class spawnhero : MonoBehaviour
{
    public GameObject objectToSpawn;
    public Transform spawnPoint;
    public Button spawnbutton;
    public int currencyCost = 1;
    public recurse recurse;

    private void Start()
    {
        spawnbutton.onClick.AddListener(SpawnObject);
    }



    void SpawnObject()
    {
        if (recurse.Resurse > 0)
        {
            if (objectToSpawn != null)
            {
                Vector2 spawnPosition = spawnPoint != null ?
                    spawnPoint.position : transform.position;

                Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);

            }
        }

        
  
    }
}
