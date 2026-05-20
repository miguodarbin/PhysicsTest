using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("碰到了");
    }

    private void OnCollisionEnter(Collision collision)
    {
        throw new NotImplementedException();
    }
}
