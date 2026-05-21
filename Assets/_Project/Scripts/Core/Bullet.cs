using System;
using System.Collections;
using System.Collections.Generic;
using _Project.Scripts;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float speed = 50;

    private float lifetime = 6;
    private float timer = 0;

    private void Update()
    {
        if (timer >= lifetime)
        {
            timer = 0;
            transform.position = Vector3.zero;
            BulletPool.Instance.pool.Release(this.gameObject);
            return;
        }

        this.transform.Translate(Vector3.forward * (speed * Time.deltaTime));
        timer += Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            return;
        }

        if (other.gameObject.TryGetComponent<IDamageable>(out IDamageable damageableObj))
        {
            damageableObj.TakeDamage(1);
        }

        if (this.gameObject.activeInHierarchy)
        {
            BulletPool.Instance.pool.Release(this.gameObject);
        }
    }
}