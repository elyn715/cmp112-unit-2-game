using System;
using UnityEngine;

public class bullet : MonoBehaviour
{
    public float speed = 5.0f;
    [NonSerialized] public Vector2 target;
    void FixedUpdate()
    {
        transform.position += new Vector3(target.x * speed * Time.deltaTime, target.y * speed * Time.deltaTime, 0);
    }
}
