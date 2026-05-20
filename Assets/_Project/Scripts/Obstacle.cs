using System.Collections;
using System.Collections.Generic;
using _Project.Scripts;
using UnityEngine;

public class Obstacle : MonoBehaviour, IDamageable
{
    private int hp = 3;

    public int Hp
    {
        get { return hp; }
        set
        {
            hp = value;
            hp = Mathf.Clamp(hp, 0, 3);
            if (hp == 0)
            {
                DestorySelf();
            }
        }
    }

    public void TakeDamage(int damage)
    {
        Hp -= damage;
    }

    private void DestorySelf()
    {
        Destroy(gameObject);
    }
}