using System;
using System.Collections;
using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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

    private int seconds_since_start = 0;
    private bool waiting_for_second = false;
    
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
    public int attack = 1;
    public int max_health = 50;
    public int health = 50;
    private Vector3 start_pos;

    private int money = 0;
    private int max_potions = 1;
    private int potions = 1;
    [NonSerialized] public int enemies_defeated;

    [NonSerialized] public sword sword;

    [NonSerialized] public bool reset_pending = false;

    public bool can_sprint = false;
    private float speed_mod = 1.0f;

    public bool knockback_immune = false;

    public bool can_double_jump = false;
    private bool used_double_jump = false;
    
    public int get_money() {return money;}

    public void subtract_money(int amount)
    {
        money -= amount;
        if (money < 0) money = 0;
    }

    public String get_time_survived()
    {
        int minutes = seconds_since_start / 60;
        int seconds = seconds_since_start - (minutes * 60);
        String seconds_string = "";
        if (seconds < 10) seconds_string += "0";
        seconds_string += seconds.ToString();

        return minutes.ToString() + ":" + seconds_string;
    }

    IEnumerator seconds_update()
    {
        waiting_for_second = true;
        yield return new WaitForSeconds(1);
        ++seconds_since_start;
        //update text
        in_game_ui.instance.timer_text.text = get_time_survived();
        waiting_for_second = false;
    }
    
    void reset()
    {
        enemies_defeated = 0;
        
        health = max_health;
        in_game_ui.instance.health_text.text = "health: " + health;
        in_game_ui.instance.money_text.text = "money: " + money;
        potions = max_potions;
        in_game_ui.instance.potion_text.text = "potions: " + potions;

        dir = FacingDir.RIGHT;
        transform.position = start_pos;
        seconds_since_start = 0;
        seconds_update();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sword = GetComponentInChildren<sword>();
        
        start_pos = transform.position;
        
        in_game_ui.instance.health_text.text = "health: " + health;
        in_game_ui.instance.money_text.text = "money: " + money;
        in_game_ui.instance.potion_text.text = "potions: " + potions;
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

    void OnItem(InputValue value)
    {
        if (potions > 0)
        {
            health += 50;
            if (health > max_health) health = max_health;
            --potions;
            in_game_ui.instance.potion_text.text = "potions: " + potions;
            in_game_ui.instance.health_text.text = "health: " + health;
        }
    }
    
    public FacingDir get_facing_dir(){return dir;}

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
        else if (can_double_jump && !used_double_jump)
        {
            used_double_jump = true;
            jump_started = true;
        }
    }

    void OnSprint(InputValue value)
    {
        if (can_sprint && !airbourne)
        {
            //set speed mod
            speed_mod *= 2.0f;
        }
    }

    void Update()
    {
        //unspeed
        if (can_sprint && speed_mod != 0 && Keyboard.current.leftCtrlKey.wasReleasedThisFrame)
        {
            speed_mod = 1.0f;
        }
    }

    void FixedUpdate()
    {
        if (knockback_immune)
        {
            GetComponent<Rigidbody2D>().linearVelocityX = 0;
        }
        
        Vector3 move = new Vector3(move_x * speed * speed_mod * Time.deltaTime, 0.0f, 0.0f);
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
        
        if (reset_pending)
        {
            reset(); 
            spawner.instance.reset();
            reset_pending = false;
        }

        if (!waiting_for_second) StartCoroutine(seconds_update());
    }

    public int wall_jump_window = 0;

    public void increase_money()
    {
        ++money;
        in_game_ui.instance.money_text.text = "money: " + money;
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor"))
        {
            airbourne = false;
            used_wall_jump = false;
            used_double_jump = false;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("wall"))
        {
            can_wall_jump = true;
            wall_jump_window = 10;
        }
        else if (collision.gameObject.CompareTag("enemy"))
        {
            health -= 1;

            if (health < 0) health = 0;
            
            in_game_ui.instance.health_text.text = "health: " + health;
            
            if (health <= 0)
            {
                upgrades.instance.show_end_screen();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("bullet"))
        {
            Destroy(collision.gameObject);
            health -= 10;
            
            if (health < 0) health = 0;
            
            in_game_ui.instance.health_text.text = "health: " + health;
            
            if (health <= 0)
            {
                upgrades.instance.show_end_screen();
            }
        }
    }
}
