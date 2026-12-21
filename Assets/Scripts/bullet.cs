using System;
using UnityEngine;

public class bullet : MonoBehaviour
{
    //general
    public float speed = 5.0f;
    public float lifetime = 10.0f;
    
    //direction to move in
    [NonSerialized] public Vector2 target;
    
    void Start()
    {
        //destroy if it lives too long, as it likely missed the player
        Destroy(gameObject, lifetime);
    }
    
    void FixedUpdate()
    {
        //move towards target
        transform.position += new Vector3(target.x * speed * Time.deltaTime, target.y * speed * Time.deltaTime, 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        //delete if it collides with player sword
        if(collision.CompareTag("sword")) Destroy(gameObject);
    }
}
