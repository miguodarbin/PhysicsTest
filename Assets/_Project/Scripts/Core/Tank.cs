using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Tank : MonoBehaviour
{
    public Transform emission;
    private Rigidbody rb;
    public float speed = 20;
    public float rotationSpeed = 2;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private float inputVertical;
    private float inputHorizontal;


    public event UnityAction<float> onMove;
    public event UnityAction onStop;

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))
        {
            JudgeInput();
            rb.velocity = (inputVertical * speed) * transform.forward;
        }

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D))
        {
            JudgeInput();
            rb.angularVelocity = (inputHorizontal * rotationSpeed) * transform.up;
            onMove?.Invoke(inputHorizontal);
        }
    }

    Collider[] results = new Collider[10];

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D))
        {
            onStop?.Invoke();
        }

        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            int count = Physics.OverlapBoxNonAlloc(transform.TransformPoint(new Vector3(0, 0, 1)), new Vector3(1, 1, 1), results, Quaternion.identity,
                1 << LayerMask.NameToLayer("Obstacle"));
            for (int i = 0; i < count; i++)
            {
                Debug.Log(results[i].name);
            }
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            int count = Physics.OverlapSphereNonAlloc(transform.position, 10f, results,
                1 << LayerMask.NameToLayer("Obstacle"));
            for (int i = 0; i < count; i++)
            {
                Debug.Log(results[i].name);
            }
        }
    }

    private void JudgeInput()
    {
        inputVertical = Input.GetAxis("Vertical");
        inputHorizontal = Input.GetAxisRaw("Horizontal");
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
        GUI.Label(new Rect(10, 210, 100, 100), $"", style);
    }
}