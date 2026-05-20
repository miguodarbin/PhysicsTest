using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("碰到了");
    }
    private void OnCollisionExit(Collision collision)
    {
        Debug.Log("离开了");
    }
    private void OnCollisionStay(Collision collision)
    {
        Debug.Log("亲密中");
    }
}
