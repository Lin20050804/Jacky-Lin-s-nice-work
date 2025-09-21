using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AICarCtrl : MonoBehaviour
{
    [SerializeField] Transform InitTarget;

    Material TempMaterial;

    void Start()
    {
        SetColor();
        RandomAbility();
        //GetComponent<NavMeshAgent>().SetDestination(InitTarget.position + Vector3.up);
    }

    public void StartRace()
    {
        GetComponent<NavMeshAgent>().SetDestination(InitTarget.position + Vector3.up);
    }

    public void EndRace()
    {
        GetComponent<NavMeshAgent>().enabled = false;
    }

    public void UpdateTarget(Transform newTarget)
    {
        GetComponent<NavMeshAgent>().SetDestination(newTarget.position + Vector3.up);
    }

    void SetColor()
    {
        var mesh = GetComponentInChildren<MeshRenderer>();
        TempMaterial = Instantiate(mesh.material);
        TempMaterial.color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
        mesh.material = TempMaterial;
    }

    void RandomAbility()
    {
        var _nav = GetComponent<NavMeshAgent>();
        _nav.speed = 10 + Random.Range(0f, 10f);
        _nav.angularSpeed = 720 + 720 * Random.Range(0f, 1f);
        _nav.acceleration = Random.Range(2f, 5f);
    }
}
