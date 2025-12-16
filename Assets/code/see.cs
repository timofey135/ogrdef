using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class see : MonoBehaviour
{

    private ogr target;



    public ogr Target => target;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "ogr")
        {
            if (target == null)
                target = collision.gameObject.GetComponent<ogr>();

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "ogr")
        {

            var temp = collision.gameObject.GetComponent<ogr>();
            if (target == temp)
                target = null;
        }
    }
}
