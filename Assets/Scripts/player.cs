using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{
    private float move_x;
    private float move_y;
    public float speed = 5.0f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnMove(InputValue value)
    {
        move_x = value.Get<Vector2>().x;
        move_y = value.Get<Vector2>().y;
    }

    void FixedUpdate()
    {
        Vector3 move = new Vector3(move_x * speed * Time.deltaTime, move_y * speed * Time.deltaTime);
        transform.position += move;
    }
}
