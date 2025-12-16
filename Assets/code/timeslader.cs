using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class timeslader : MonoBehaviour
{
    public Slider slader;

    public float lifeTime = 60f;
    private float gameTime;
    private void Update()
    {
        slader.value = lifeTime;
        gameTime += 1 * Time.deltaTime;
        if (gameTime >= 1)
        {
            lifeTime -= 1;
            gameTime = 0;
        }


    }
}