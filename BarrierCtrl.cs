using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarrierCtrl : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject, 1f);
    }
}
