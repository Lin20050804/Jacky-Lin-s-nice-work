using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

[Serializable]
public class AxleInfo
{
    public WheelCollider leftWheel;
    public WheelCollider rightWheel;
    public bool motor;
    public bool steering;
}

public class SimpleCarController : MonoBehaviour
{
    public List<AxleInfo> axleInfos;
    public float maxMotorTorque;
    public float maxSteeringAngle;

    [SerializeField] Camera CamL, CamR;

    [SerializeField] GameObject Pref_Banana, Pref_Barrier;

    bool isFrozen = true;

    bool Item1 = true, Item2 = true;

    Material TempMaterial;

    // finds the corresponding visual wheel
    // correctly applies the transform
    public void ApplyLocalPositionToVisuals(WheelCollider collider)
    {
        if (collider.transform.childCount == 0)
        {
            return;
        }

        Transform visualWheel = collider.transform.GetChild(0);

        Vector3 position;
        Quaternion rotation;
        collider.GetWorldPose(out position, out rotation);

        visualWheel.transform.position = position;
        visualWheel.transform.rotation = rotation;
    }

    private void Update()
    {
        CamL.enabled = Input.GetKey(KeyCode.Q);
        CamR.enabled = Input.GetKey(KeyCode.E);
        if (!isFrozen && Item1 && Input.GetKeyDown(KeyCode.LeftControl))
        {
            UseBanana();
        }
        if (!isFrozen && Item2 && Input.GetKeyDown(KeyCode.LeftAlt))
        {
            UseBarrier();
        }
    }

    public void FixedUpdate()
    {
        if (isFrozen)
            return;

        float motor = maxMotorTorque * Input.GetAxis("Vertical");
        float steering = maxSteeringAngle * Input.GetAxis("Horizontal");

        foreach (AxleInfo axleInfo in axleInfos)
        {
            if (axleInfo.steering)
            {
                axleInfo.leftWheel.steerAngle = steering;
                axleInfo.rightWheel.steerAngle = steering;
            }
            if (axleInfo.motor)
            {
                axleInfo.leftWheel.motorTorque = motor;
                axleInfo.rightWheel.motorTorque = motor;
            }
            ApplyLocalPositionToVisuals(axleInfo.leftWheel);
            ApplyLocalPositionToVisuals(axleInfo.rightWheel);
        }
    }

    private void Start()
    {
        var mesh = GetComponentInChildren<MeshRenderer>();
        TempMaterial = Instantiate(mesh.material);
        TempMaterial.color = GlobalVar.SelectedColor;
        mesh.material = TempMaterial;
    }

    public void SetFreeze(bool b)
    {
        isFrozen = b;
    }

    void UseBanana()
    {
        Item1 = false;
        var _banana = Instantiate(Pref_Banana);
        _banana.transform.position = transform.position + transform.forward * -5 + Vector3.down * 0.9f;
    }

    void UseBarrier()
    {
        Item2 = false;
        var _banana = Instantiate(Pref_Barrier);
        _banana.transform.position = transform.position + transform.forward * 20 + Vector3.down * 0.9f;
    }

}