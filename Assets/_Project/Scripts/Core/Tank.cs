using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank : MonoBehaviour
{
    public Transform emission;
    private Rigidbody rb;
    private float speed = 10;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private float inputVertical;
    private float inputHorizontal;


    private void Update()
    {
        inputVertical = Input.GetAxis("Vertical");
        inputHorizontal = Input.GetAxisRaw("Horizontal");
    }

    private void FixedUpdate()
    {
        Move();
    }


    private void Move()
    {
        rb.AddRelativeForce(speed * inputVertical * Vector3.forward, ForceMode.Acceleration);
        rb.AddRelativeTorque(speed * inputHorizontal * Vector3.up, ForceMode.Acceleration);
    }

    private void Fire()
    {
        BulletPool.Instance.GetBullet(emission.position, emission.rotation);
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 40;
        GUI.Label(new Rect(10, 10, 100, 100), $"{inputHorizontal}", style);
        //GUI.Label(new Rect(10, 210, 100, 100), "playerToTargetWorldDirection " + playerToTargetWorldDirection, style);
    }
}