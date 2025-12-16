using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class hpbar_home : MonoBehaviour
{
    public Slider slider;
    private float maxHealth = 100f;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "ogr")
        {
            maxHealth -= 5;
            slider.value = maxHealth / 100;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "ogr")
        {
            maxHealth -= 5;
            slider.value = maxHealth / 100;
        }
    }

}
