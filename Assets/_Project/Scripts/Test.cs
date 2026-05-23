using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCube2 : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 10f;


    [SerializeField] private float jumpImpulse = 3f;

    private Rigidbody2D _rigidbody;
    private float _horizontalInput;
    private bool _jumpRequested;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _horizontalInput = Input.GetAxis("Horizontal");

        if (Input.GetButtonDown("Jump"))
        {
            _jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        Move();
        JumpIfRequested();
    }

    private void Move()
    {
        Vector2 velocity = _rigidbody.velocity;
        velocity.x = _horizontalInput * moveSpeed;
        _rigidbody.velocity = velocity;
    }

    private void JumpIfRequested()
    {
        if (!_jumpRequested)
        {
            return;
        }

        _jumpRequested = false;
        _rigidbody.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
    }
}
