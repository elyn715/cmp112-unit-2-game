using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{
    private float move_x;
    private float move_y;
    public float speed = 5.0f;
    public float jump = 2.0f;
    private bool jump_started = false;
    private bool airbourne = false;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnMove(InputValue value)
    {
        move_x = value.Get<Vector2>().x;
    }

    void OnJump(InputValue value)
    {
        if (!airbourne)
        {
            jump_started = true;
            airbourne = true;
        }
    }

    void FixedUpdate()
    {
        Vector3 move = new Vector3(move_x * speed * Time.deltaTime, 0.0f, 0.0f);
        if (jump_started)
        {
            rb.AddForce(new Vector2(0.0f, jump), ForceMode2D.Impulse);
            jump_started = false;
        }
        transform.position += move;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("floor collision enter");
        if (collision.gameObject.CompareTag("floor")) airbourne = false;
    }
}
