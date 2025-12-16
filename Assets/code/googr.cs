using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class googr : MonoBehaviour
{
    private GameObject home;
    private int currenthome;
    public float Speed;

    private Vector2 target;
 
    void Start()
    {
        home = GameObject.FindGameObjectWithTag("home");
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, home.transform.position, Speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
}
