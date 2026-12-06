using System;
using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public enum FacingDir {LEFT, RIGHT};

public class player : MonoBehaviour
{
    public static player instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }
    
    private float move_x;
    private float move_y;
    public float speed = 5.0f;
    public float jump = 2.0f;
    private bool jump_started = false;
    private bool airbourne = false;
    private bool can_wall_jump = false;
    private bool used_wall_jump = false;
    private FacingDir dir = FacingDir.RIGHT;
    private Rigidbody2D rb;
    private int attack = 1;

    private int money = 0;
    public TMP_Text money_text;

    [NonSerialized] public sword sword;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sword = GetComponentInChildren<sword>();
    }

    void OnMove(InputValue value)
    {
        move_x = value.Get<Vector2>().x;
        if(move_x < 0)
        {
            dir = FacingDir.LEFT;
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else if(move_x > 0)
        {
            dir = FacingDir.RIGHT;
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
    }
    
    public FacingDir get_facing_dir(){return dir;}
    public int get_attack(){return attack;}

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
        else if (collision.gameObject.CompareTag("money"))
        {
            ++money;
            money_text.text = "money: " + money;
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
