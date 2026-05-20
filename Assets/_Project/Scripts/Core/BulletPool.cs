using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class BulletPool : MonoBehaviour
{
    public GameObject bulletPrefab;
    public ObjectPool<GameObject> pool;
    public static BulletPool Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            InitializePool();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void InitializePool()
    {
        pool = new ObjectPool<GameObject>(CreateFunc, ActionOnGet, ActionOnRelease, ActionOnDestroy, true, 5, 10);
    }

    private GameObject CreateFunc()
    {
        GameObject bullet = GameObject.Instantiate(bulletPrefab);
        bullet.SetActive(false);
        return bullet;
    }

    private void ActionOnGet(GameObject bullet)
    {
        bullet.SetActive(true);
    }

    private void ActionOnRelease(GameObject bullet)
    {
        bullet.SetActive(false);
    }

    private void ActionOnDestroy(GameObject bullet)
    {
        Destroy(bullet);
    }

    public void GetBullet(Vector3 inEmission, Quaternion inRotation)
    {
        GameObject bullet = pool.Get();
        bullet.transform.position = inEmission;
        bullet.transform.rotation = inRotation;
    }
}