using NUnit.Framework.Constraints;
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
    private bool can_wall_jump = false;
    private bool used_wall_jump = false;
    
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
        else if (can_wall_jump && !used_wall_jump)
        {
            used_wall_jump = true;
            jump_started = true;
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

        if (wall_jump_window > 0) --wall_jump_window;
        if (wall_jump_window == 0)
        {
            can_wall_jump = false;
        }
    }

    public int wall_jump_window = 0;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor"))
        {
            airbourne = false;
            used_wall_jump = false;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("wall"))
        {
            can_wall_jump = true;
            wall_jump_window = 10;
        }
    }
}
