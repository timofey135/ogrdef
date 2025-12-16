using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class hero : MonoBehaviour
{
    Transform target;
    public float Speed = 2;

    private Vector2 wision;

    private float maxHealth = 25f;
    private float currentHealth;
    public see vision;
    private string damageTag = "ogr";
    private int damagePerHit = 5;
    private float damageInterval = 3f;
    private float currentCooldown = 0f;
    private float attackTimer;
    private bool canTakeDamage = true;

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {

        currentCooldown -= Time.deltaTime;
        if (vision.Target != null)
        {
            Transform enemy = vision.Target.transform;
            transform.position = Vector2.MoveTowards(transform.position, enemy.position, Speed * Time.deltaTime);
            Attack();
        }
    }

    private void Attack()
    {
        vision.Target.TakeDamadge(damagePerHit);

    }
    public void Damadge(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

}
