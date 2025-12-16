using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;
using System.Threading;

public class recurse : MonoBehaviour
{
    public TMP_Text Resurs;
    public hero Hero;
    public Button BuyButton;


    public bool Item1 = false;
    public GameObject Purchased1;

    public int Resurse = 0;
    [SerializeField] private int price = 1;

    private void Start()
    {
        //System.Threading.Thread.Sleep(50);
        StartCoroutine(ResourceCycle());
        BuyButton.onClick.AddListener(buy);

    }
    IEnumerator ResourceCycle()
    {
        while (true)
        {
            Resurse += 1;
            Resurs.text = Resurse.ToString();
            Debug.Log(Resurse);
            yield return new WaitForSeconds(3);
        }
    }
    private void buy()
    {
        if (Resurse >= 1)
        {
            Resurse -= 1;
            Resurs.text = Resurse.ToString();
        }
        else
        {
        
        }
       
    }
}
