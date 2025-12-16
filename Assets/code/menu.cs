using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class ScenseTransition : MonoBehaviour
{
    public int sceneNumber;
    public void Transition()
    { 
        SceneManager.LoadScene(sceneNumber);
    }
}