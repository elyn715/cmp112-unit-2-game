using UnityEngine;

public class bullet : MonoBehaviour
{
    public float speed = 5.0f;
    void FixedUpdate()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }
}
