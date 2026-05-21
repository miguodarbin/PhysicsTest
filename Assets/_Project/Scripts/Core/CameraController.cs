using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public Vector3 toCameraVector;
    public Vector3 cameraPosition;

    void Start()
    {
        toCameraVector = transform.position - target.position;
    }


    void LateUpdate()
    {
        cameraPosition = target.position + target.TransformVector(toCameraVector);
        transform.position = cameraPosition;
        transform.LookAt(target.TransformPoint(Vector3.forward * 10));
    }
}