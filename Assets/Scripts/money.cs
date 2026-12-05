using System;
using UnityEngine;

public class money : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            spawner.instance.money_pool.Release(this);
        }
    }
}
