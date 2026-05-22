using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestRaycast : MonoBehaviour
{
    private Ray ray;

    private RaycastHit hitInfo;
    private RaycastHit[] hitInfos = new RaycastHit[10];

    private void Update()
    {
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Debug.DrawRay(ray.origin, ray.direction * 100, Color.green);

        if (Input.GetMouseButtonDown(0))
        {
            int count = Physics.RaycastNonAlloc(ray, hitInfos, 1000, 1 << LayerMask.NameToLayer("Obstacle"));

            for (int i = 0; i < count; i++)
            {
                Debug.Log(hitInfos[i].transform.name);
            }   
        }
    }
}