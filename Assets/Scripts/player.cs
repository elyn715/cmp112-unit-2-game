using System;
using System.Collections;
using NUnit.Framework.Constraints;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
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
        else
        {
            Destroy(gameObject);
        }

        input = GetComponent<PlayerInput>();
    }

    [NonSerialized] public PlayerInput input;
    
    private float move_x;
    private float move_y;
    public float speed = 5.0f;
    public float jump = 2.0f;
    private bool jump_started = false;
    [NonSerialized] public bool airbourne = false;
    private bool can_wall_jump = false;
    private bool used_wall_jump = false;
    private FacingDir dir = FacingDir.RIGHT;
    private Rigidbody2D rb;
    public int attack = 1;
    public int max_health = 50;
    public int health = 50;
    private Vector3 start_pos;
    public SpriteRenderer sprite;
    private ParticleSystem particles;

    public int deaths = 0;

    public int money = 0;
    public int max_potions = 1;
    public int potions = 1;
    [NonSerialized] public int enemies_defeated;

    [NonSerialized] public sword sword;

    public bool can_sprint = false;
    private float speed_mod = 1.0f;

    public bool knockback_immune = false;

    public bool can_double_jump = false;
    private bool used_double_jump = false;

    public bool can_dodge = false;
    public float dodge_cooldown = 1.0f;
    private bool is_dodging = false;
    //dodge parameters
    public float sharpness = 3.0f;
    private float time = 0.5f;
    private float dodge_start_time = 0.0f;
    private float dodge_start_x = 0.0f;
    
    //ground pound stuff
    public bool can_ground_pound = false;
    public float ground_pound_speed = 10.0f;
    [NonSerialized] public bool is_ground_pounding = false;
    public float ground_pound_knockback = 1000.0f;
    public float ground_pound_radius = 2.0f;

    public UnityEvent shake_event;

    public int enemy_target_count = 100;

    private Color original_colour;
    
    
    public void defeat_enemy()
    {
        ++enemies_defeated;
        if (enemies_defeated >= enemy_target_count)
        {
            //end game
            //lower time scale
            //hide in game ui
            //show win screen
            //save game
            Debug.Log("target met");
            Time.timeScale = 0;

            ending_buttons.instance.update_details();
            camera.instance.play_win_music();
            
            save_data.instance.save_player_data();

            canvas_control.instance.game_to_end();
        }
    }
    
    public void subtract_money(int amount)
    {
        money -= amount;
        if (money < 0) money = 0;
    }
    
    public void reset()
    {
        enemies_defeated = 0;
        health = max_health;
        potions = max_potions;

        dir = FacingDir.RIGHT;
        transform.position = start_pos;
        //update ui
        in_game_ui.instance.reset();

        sprite.color = original_colour;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sword = GetComponentInChildren<sword>();
        particles = GetComponent<ParticleSystem>();
        
        save_data.instance.load_player_data();
        
        start_pos = transform.position;
        
        health = max_health;
        potions = max_potions;
        
        in_game_ui.instance.health_text.text = health.ToString();
        in_game_ui.instance.money_text.text = money + " money";
        in_game_ui.instance.potion_text.text = potions + " potions";
        
        original_colour = sprite.color;
        Debug.Log("original colour is " + original_colour);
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
        if (potions > 0 && health > 0)
        {
            health += 50;
            if (health > max_health) health = max_health;
            --potions;
            in_game_ui.instance.potion_text.text = potions + " potions";
            in_game_ui.instance.health_text.text = health.ToString();
            in_game_ui.instance.update_health_bar();
            
            camera.instance.play_potion();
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
            particles.Play();
        }
    }
    
    void OnDodge(InputValue value)
    {
        if (can_dodge && !is_dodging)
        {
            is_dodging = true;
            dodge_start_time = Time.time;
            dodge_start_x = transform.position.x;
        }
    }
    
    void OnAttack()
    {
        sword.attack();
    }
    
    void OnTeleport(InputValue value)
    {
        sword.teleport();
    }


    private bool check_controller_for_unspeed()
    {
        if (canvas_control.instance.use_controller) return Gamepad.current.leftTrigger.wasReleasedThisFrame;
        return false;
    }

    private bool check_controller_for_ground_pound()
    {
        if (canvas_control.instance.use_controller) return Gamepad.current.leftStick.down.wasPressedThisFrame ||
                                                           Gamepad.current.dpad.down.wasPressedThisFrame;
        return false;
    }
    
    
    
    void Update()
    {
        //unspeed
        if (can_sprint && speed_mod != 0 &&
            (Keyboard.current.leftCtrlKey.wasReleasedThisFrame || check_controller_for_unspeed()))
        {
            speed_mod = 1.0f;
            particles.Stop();
        }
        
        //ground pound
        if (can_ground_pound && airbourne &&
            (Keyboard.current.downArrowKey.wasPressedThisFrame || check_controller_for_ground_pound()) && !is_ground_pounding)
        {
            is_ground_pounding = true;
        }
    }

    public float footstep_interval = 0.2f;
    private bool footstep_wait = false;
    IEnumerator play_footstep()
    {
        footstep_wait = true;
        yield return new WaitForSeconds(footstep_interval / speed_mod);
        camera.instance.play_footstep();
        footstep_wait = false;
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
            if (speed_mod != 1)
            {
                //Debug.Log("stopped in update");
                particles.Stop();
            }
            
            //Debug.Log("reset y for player");
            rb.linearVelocityY = 0;
            rb.AddForce(new Vector2(0.0f, jump), ForceMode2D.Impulse);
            jump_started = false;
        }
        if(!is_dodging && !is_ground_pounding && !sword.teleport_started && !camera.instance.is_shaking)
        {
            transform.position += move;

            if (move.x != 0 && !airbourne)
            {
                if(!footstep_wait) StartCoroutine(play_footstep());
            }
        }

        if (wall_jump_window > 0) --wall_jump_window;
        if (wall_jump_window == 0)
        {
            can_wall_jump = false;
        }


        if (is_dodging)
        {
            //use x = (sharpness(time passed - time))^2
            float time_passed = Time.time - dodge_start_time;

            float x = (sharpness * (time_passed - time)) * (sharpness * (time_passed - time));
            if (dir == FacingDir.LEFT) transform.position -= new Vector3(x, 0.0f, 0.0f);
            else transform.position += new Vector3(x, 0.0f, 0.0f);

            if (time_passed >= time) is_dodging = false;
        }
        
        //ground pound stuff
        if (can_ground_pound && is_ground_pounding)
        {
            //if still airbourne
            //send player down at ground pound speed, do not let x movement through
            //stop when player hits ground, add an x force to all enemies in the area
            if (airbourne)
            {
                transform.position -= new Vector3(0.0f, ground_pound_speed * Time.deltaTime, 0.0f);
            }
        }
    }

    public int wall_jump_window = 0;

    public void increase_money()
    {
        ++money;
        in_game_ui.instance.money_text.text = money + " money";
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor"))
        {
            airbourne = false;
            used_wall_jump = false;
            used_double_jump = false;

            if (speed_mod != 1)
            {
                Debug.Log("played in enter");
                particles.Play();
            }

            if (is_ground_pounding)
            {
                is_ground_pounding = false;
                
                shake_event.Invoke();
                
                //add forces to all enemies in the area

                foreach (enemy enemy in FindObjectsByType<enemy>())
                {
                    if (enemy.isActiveAndEnabled)
                    {
                        //find distance
                        float distance = Vector3.Distance(transform.position, enemy.transform.position);
                        Debug.Log(distance);
                        
                        if (Math.Abs(distance) <= ground_pound_radius)
                        {
                            if (enemy.transform.position.x < transform.position.x)
                            {
                                //send left
                                enemy.rb.AddForce(new Vector2(-ground_pound_knockback, 0));
                            }
                            else enemy.rb.AddForce(new Vector2(ground_pound_knockback, 0));
                        }
                    }
                }
                
                camera.instance.play_ground_pound();
            }
        }
        else if (collision.gameObject.CompareTag("wall"))
        {
            can_wall_jump = true;
            wall_jump_window = 10;
            used_wall_jump = false;
        }
    }

    private bool feedback_running = false;
    IEnumerator damage_feedback()
    {
        feedback_running = true;
        
        camera.instance.play_player_damage();
        
        //Get base details
        Color base_color = sprite.color;
        
        //Highlight and wait
        sprite.color = Color.grey;
        yield return new WaitForSeconds(0.005f);
        
        //Reset and wait
        sprite.color = base_color;
        yield return new WaitForSeconds(0.005f);

        feedback_running = false;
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
            else if (!feedback_running) StartCoroutine(damage_feedback());
            
            in_game_ui.instance.health_text.text = health.ToString();
            
            if (health <= 0)
            {
                upgrades.instance.show_end_screen();
                ++deaths;
                
                camera.instance.play_player_die();
            }
            else
            {
                in_game_ui.instance.update_health_bar();
            }
        }
        else if (collision.gameObject.CompareTag("floor")) airbourne = false;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor")) airbourne = true;
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("bullet"))
        {
            //Debug.Log("bullet collision");
            Destroy(collision.gameObject);
            health -= 10;

            if (health < 0) health = 0;
            else if (!feedback_running) StartCoroutine(damage_feedback());

            in_game_ui.instance.health_text.text = health.ToString();

            if (health <= 0)
            {
                camera.instance.play_player_die();

                upgrades.instance.show_end_screen();
                ++deaths;
            }
            else
            {
                in_game_ui.instance.update_health_bar();
            }
        }
    }
}
