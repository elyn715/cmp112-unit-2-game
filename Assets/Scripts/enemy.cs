using System;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public float speed;
    public float health = 200;
    
    void Update()
    {
        if (Mathf.Abs(player.instance.transform.position.x - transform.position.x) > 0.0001f)
        {
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, player.instance.transform.position.x, 0.0005f * speed), transform.position.y, transform.position.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("sword"))
        {
            health -= player.instance.get_attack();
            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
