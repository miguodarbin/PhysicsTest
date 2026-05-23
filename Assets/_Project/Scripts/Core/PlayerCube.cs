using System;
using UnityEngine;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerCube : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float jumpForce = 10f;
    private bool _jumpRequested = false;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            _jumpRequested = true;
        }
    }


    private void FixedUpdate()
    {
        IfJumpRequested();
        Move();
    }


    private void IfJumpRequested()
    {
        if (_jumpRequested)
        {
            _rigidbody2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            _jumpRequested = false;
        }
    }

    private void Move()
    {
        float h = Input.GetAxis("Horizontal");
        if (h == 0)
        {
            return;
        }
        Vector2 velocity = _rigidbody2D.velocity;
        velocity.x = h * moveSpeed;
        velocity.y = _rigidbody2D.velocity.y;
        _rigidbody2D.velocity = velocity;
    }
}