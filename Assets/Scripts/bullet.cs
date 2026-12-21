using System;
using UnityEngine;

public class bullet : MonoBehaviour
{
    public float speed = 5.0f;
    [NonSerialized] public Vector2 target;
    public float lifetime = 10.0f;
    private float spawn_time = 0.0f;

    void Start()
    {
        spawn_time = Time.time;
    }
    
    void FixedUpdate()
    {
        transform.position += new Vector3(target.x * speed * Time.deltaTime, target.y * speed * Time.deltaTime, 0);
        if(Time.time > spawn_time + lifetime) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("sword")) Destroy(gameObject);
    }
}
