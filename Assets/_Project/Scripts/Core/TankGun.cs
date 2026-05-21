using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TankGun : MonoBehaviour
{
    private bool isMoving = false;
    public Tank tank;

    private void OnEnable()
    {
        tank.onMove += OnMove;
        tank.onStop += OnStop;
    }

    private void OnDisable()
    {
        tank.onMove -= OnMove;
        tank.onStop -= OnStop;
    }

    private void OnMove(float inDirection)
    {
        inDirection = Mathf.Sign(inDirection);
        Quaternion result = tank.transform.rotation * Quaternion.AngleAxis(45 * inDirection, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, result, 0.1f);
    }

    private void OnStop()
    {
        StartCoroutine(BackGun());
    }

    IEnumerator BackGun()
    {
        int count = 0;
        while (count < 5)
        {
            count++;
            transform.rotation = Quaternion.Slerp(transform.rotation, tank.transform.rotation, 0.2f);
            yield return null;
        }
        transform.rotation =  tank.transform.rotation;
    }
}