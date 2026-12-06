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
    private int attack = 1;
    public int max_health = 50;
    public int health = 50;
    private Vector3 start_pos;

    private int money = 0;
    private int max_potions = 1;
    private int potions = 1;

    [NonSerialized] public sword sword;
    
    private bool reset_pending = false;
    
    //get a text field
    private TMP_Text get_field(string name)
    {
        foreach (TMP_Text text in FindObjectsByType<TMP_Text>())
        {
            if (name == text.name)
            {
                return text;
            }
        }
        return null;
    }

    IEnumerator seconds_update()
    {
        waiting_for_second = true;
        yield return new WaitForSeconds(1);
        ++seconds_since_start;
        //update text
        int minutes = seconds_since_start / 60;
        int seconds = seconds_since_start - (minutes * 60);
        String seconds_string = "";
        if (seconds < 10) seconds_string += "0";
        seconds_string += seconds.ToString();
        
        get_field("timer_text").text = minutes.ToString() + ":" + seconds_string;
        waiting_for_second = false;
    }
    
    void reset()
    {
        health = max_health;
        get_field("health_text").text = "health: " + health;
        money = 0;
        get_field("money_text").text = "money: " + money;
        potions = max_potions;
        get_field("potion_text").text = "potions: " + potions;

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
        
        get_field("health_text").text = "health: " + health;
        get_field("money_text").text = "money: " + money;
        get_field("potion_text").text = "potions: " + potions;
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
            get_field("potion_text").text = "potions: " + potions;
            get_field("health_text").text = "health: " + health;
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
        
        if (reset_pending)
        {
            reset(); 
            spawner.instance.reset();
            reset_pending = false;
        }

        if (!waiting_for_second) StartCoroutine(seconds_update());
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
            get_field("money_text").text = "money: " + money;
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
            
            get_field("health_text").text = "health: " + health;
            
            if (health <= 0)
            {
                //restart on death
                SceneManager.LoadScene(0);
                reset_pending = true;
            }
        }
    }

}
