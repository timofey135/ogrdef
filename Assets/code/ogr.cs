using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ogr : MonoBehaviour
{
    public float maxHealth = 15f;
    private float currentHealth;

    public void TakeDamadge(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
