using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BananaCtrl : MonoBehaviour
{
    [SerializeField] float RotateForce = 1000;

    private void OnTriggerEnter(Collider other)
    {
        var g = other.gameObject;
        if (g.CompareTag("AI") || g.CompareTag("Player"))
        {
            g.GetComponent<Rigidbody>().AddForceAtPosition(RandomDirNorm() * RotateForce, g.transform.position + g.transform.forward * 10, ForceMode.VelocityChange);
        }
        gameObject.SetActive(false);
    }

    Vector3 RandomDirNorm()
    {
        var v3 = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
        return v3.normalized;
    }
}
