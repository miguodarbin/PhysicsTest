using System;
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
        cam = Camera.main;
    }

    private Camera cam;
    private Ray cameraRay;
    private RaycastHit hitInfo;
    private IDragable targetDragable;

    private void Update()
    {
        cameraRay = cam.ScreenPointToRay(Input.mousePosition);
        Debug.DrawRay(cameraRay.origin, cameraRay.direction * 100, Color.red);
        if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(cameraRay, out hitInfo, 1000, 1 << LayerMask.NameToLayer("Dragable")))
            {
                hitInfo.transform.TryGetComponent<IDragable>(out targetDragable);
                targetDragable.IsChoosing = true;
            }
        }
    }

    void LateUpdate()
    {
        cameraPosition = target.position + target.TransformVector(toCameraVector);
        transform.position = cameraPosition;
        transform.LookAt(target.TransformPoint(Vector3.forward * 10));
    }
}