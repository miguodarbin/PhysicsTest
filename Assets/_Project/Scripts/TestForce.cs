using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestForce : MonoBehaviour
{
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
       
        //其实添加力，在表现上看都是给一个物体的速度做文章 
        //Impulse是一下子把力打出去，速度结果受质量影响，适合做爆发
        //Acceleration是物理步长*传入的力，速度结果不受质量影响，适合加一个不真实的加速度
        //Force是物理步长*传入的力，速度结果受质量影响，适合加一个真实的加速度
        //VelocityChange表现就是直接在速度上加上我传入的Vector3，
    }

    private void Update()
    {
        Debug.Log(rb.velocity);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.forward, ForceMode.VelocityChange);
        }
    }

    private void FixedUpdate()
    {
        //rb.AddForce(Vector3.forward * 5);
        //rb.AddRelativeForce(Vector3.forward * 10f);
        // rb.AddRelativeTorque(Vector3.up * 10);
    }
}