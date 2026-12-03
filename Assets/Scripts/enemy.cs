using System;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class enemy : MonoBehaviour
{
    public float speed;
    public float health = 200;
    public float max_scale = 2.0f;
    public float min_scale = 0.5f;

    void Start()
    {
        //randomise scale
        float random_scale = Random.Range(min_scale, max_scale);
        transform.localScale = new Vector3(random_scale, random_scale, 1);
    }
    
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
