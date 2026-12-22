using System;
using System.Collections;
using NUnit.Framework.Constraints;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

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
        input = GetComponent<PlayerInput>();
    }

    [NonSerialized] public PlayerInput input;
    
    //movement
    public float speed = 5.0f;
    public float jump = 2.0f;
    [NonSerialized] public bool airbourne = false;
    private float move_x;
    private float move_y;
    private bool jump_started = false;
    private bool can_wall_jump = false;
    private bool used_wall_jump = false;
    public int wall_jump_window = 0;
    private FacingDir dir = FacingDir.RIGHT;
    private Rigidbody2D rb;
    private Vector3 start_pos;
    
    //parameters
    public int attack = 1;
    public int max_health = 50;
    public int health = 50;
    public int money = 0;
    public int max_potions = 1;
    public int potions = 1;
    
    public Color original_colour = Color.blue;
    public SpriteRenderer sprite;
    private ParticleSystem particles;
    [NonSerialized] public sword sword;
    public UnityEvent shake_event;

    [NonSerialized] public int deaths = 0;
    [NonSerialized] public int enemies_defeated;
    public int enemy_target_count = 100;
    
    private bool feedback_running = false;
    
    //sound delay
    public float footstep_interval = 0.2f;
    private bool footstep_wait = false;
    
    //sprinting
    public bool can_sprint = false;
    private float speed_mod = 1.0f;

    //null knockback
    public bool knockback_immune = false;

    //double jump
    public bool can_double_jump = false;
    private bool used_double_jump = false;

    //dodge
    public bool can_dodge = false;
    public float dodge_cooldown = 1.0f;
    private bool is_dodging = false;
    public float dodge_sharpness = 1.2f;
    private float dodge_time = 0.5f;
    private float dodge_start_time = 0.0f;
    private float dodge_start_x = 0.0f;
    
    //ground pound
    public bool can_ground_pound = false;
    public float ground_pound_speed = 10.0f;
    public float ground_pound_knockback = 1000.0f;
    public float ground_pound_radius = 2.0f;
    [NonSerialized] public bool is_ground_pounding = false;
    
    //defeat enemy, end game if target met
    public void defeat_enemy()
    {
        //increase count
        ++enemies_defeated;
        if (enemies_defeated >= enemy_target_count) canvas_control.instance.game_to_end(); //target met
    }
    
    //reset for next run
    public void reset()
    {
        //reset parameters
        enemies_defeated = 0;
        health = max_health;
        potions = max_potions;
        dir = FacingDir.RIGHT;
        transform.position = start_pos;
        sprite.color = original_colour;
    }

    void Start()
    {
        //get components, set initial values
        rb = GetComponent<Rigidbody2D>();
        sword = GetComponentInChildren<sword>();
        particles = GetComponent<ParticleSystem>();
        health = max_health;
        potions = max_potions;
        start_pos = transform.position;
        sprite.color = original_colour;
        
        //load data
        save_data.instance.load_player_data();
        
        //update ui
        in_game_ui.instance.update_health_bar();
        in_game_ui.instance.update_money_potions();
    }

    void OnMove(InputValue value)
    {
        //rotate sprite to face move direction
        move_x = value.Get<Vector2>().x;
        if(move_x < 0)
        {
            //face left
            dir = FacingDir.LEFT;
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else if(move_x > 0)
        {
            //face right
            dir = FacingDir.RIGHT;
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
    }

    void OnItem(InputValue value)
    {
        //use potion if available
        if (potions > 0 && health > 0)
        {
            //increase and validate health
            health += 50;
            if (health > max_health) health = max_health;
            
            --potions;
            
            //update ui
            in_game_ui.instance.update_money_potions();
            in_game_ui.instance.update_health_bar();
            
            //play sound
            camera.instance.play_potion();
        }
    }
    
    public FacingDir get_facing_dir(){return dir;}

    void OnJump(InputValue value)
    {
        //only jump if on the ground, on a wall, or has a double jump
        if (!airbourne)
        {
            //on ground
            jump_started = true;
            airbourne = true;
        }
        else if (can_wall_jump && !used_wall_jump)
        {
            //on wall
            used_wall_jump = true;
            jump_started = true;
        }
        else if (can_double_jump && !used_double_jump)
        {
            //has double jump
            used_double_jump = true;
            jump_started = true;
        }
    }

    void OnSprint(InputValue value)
    {
        //can only start sprinting if on the ground
        if (can_sprint && !airbourne)
        {
            //set speed mod, emit particles
            speed_mod *= 2.0f;
            particles.Play();
        }
    }
    
    void OnDodge(InputValue value)
    {
        //can only dodge if not already dodging
        if (can_dodge && !is_dodging)
        {
            //set dodge data
            is_dodging = true;
            dodge_start_time = Time.time;
            dodge_start_x = transform.position.x;
        }
    }
    
    //sword attack
    void OnAttack()
    {
        sword.attack();
    }
    
    //sword teleport
    void OnTeleport(InputValue value)
    {
        sword.teleport();
    }
    
    //controller checks - only used if a controller was connected on startup
    private bool check_controller_for_unspeed()
    {
        //check if L2 was released
        if (canvas_control.instance.use_controller) return Gamepad.current.leftTrigger.wasReleasedThisFrame;
        return false;
    }

    private bool check_controller_for_ground_pound()
    {
        //check if down was pressed
        if (canvas_control.instance.use_controller) return Gamepad.current.leftStick.down.wasPressedThisFrame ||
                                                           Gamepad.current.dpad.down.wasPressedThisFrame;
        return false;
    }
    
    void Update()
    {
        //check for sprint stop
        if (can_sprint && speed_mod != 0 && (Keyboard.current.leftCtrlKey.wasReleasedThisFrame || check_controller_for_unspeed()))
        {
            //reset speed, stop particles
            speed_mod = 1.0f;
            particles.Stop();
        }
        
        //check for ground pound
        if (can_ground_pound && airbourne && (Keyboard.current.downArrowKey.wasPressedThisFrame || check_controller_for_ground_pound()) && !is_ground_pounding)
        {
            is_ground_pounding = true;
        }
    }
    
    //play footstep sound with delay
    IEnumerator play_footstep()
    {
        footstep_wait = true;
        
        //wait - changes with sprint
        yield return new WaitForSeconds(footstep_interval / speed_mod);
        
        //play sound
        camera.instance.play_footstep();
        footstep_wait = false;
    }

    void FixedUpdate()
    {
        Vector3 move = new Vector3(move_x * speed * speed_mod * Time.deltaTime, 0.0f, 0.0f);
        
        //reset x force if null knockback
        if (knockback_immune) GetComponent<Rigidbody2D>().linearVelocityX = 0;
        
        //jump check
        if (jump_started)
        {
            //do not emit sprint particles if not on the ground
            if (speed_mod != 1) particles.Stop();
            
            //remove gravity force, add jump force
            rb.linearVelocityY = 0;
            rb.AddForce(new Vector2(0.0f, jump), ForceMode2D.Impulse);
            jump_started = false;
        }
        
        //check if it can move - blocked while performing certain actions
        if(!is_dodging && !is_ground_pounding && !sword.teleport_started && !camera.instance.is_shaking)
        {
            //move
            transform.position += move;

            //play footstep sound while on the ground
            if (move.x != 0 && !airbourne) if(!footstep_wait) StartCoroutine(play_footstep());
        }

        //wall jump window - the player has a small window after leaving the wall to use the wall jump
        if (wall_jump_window > 0) --wall_jump_window;
        if (wall_jump_window == 0) can_wall_jump = false;
        
        //dodge
        if (is_dodging)
        {
            //uses quadratic curve to get x over time
            //use x = (sharpness(time passed - time))^2
            float time_passed = Time.time - dodge_start_time;

            //calculate x, add in the direction facing
            float x = (dodge_sharpness * (time_passed - dodge_time)) * (dodge_sharpness * (time_passed - dodge_time));
            if (dir == FacingDir.LEFT) transform.position -= new Vector3(x, 0.0f, 0.0f);
            else transform.position += new Vector3(x, 0.0f, 0.0f);

            //end dodge if dodge time elapsed
            if (time_passed >= dodge_time) is_dodging = false;
        }
        
        //ground pound - only if airbourne
        //add downwards force
        if (can_ground_pound && is_ground_pounding && airbourne) transform.position -= new Vector3(0.0f, ground_pound_speed * Time.deltaTime, 0.0f);
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("floor"))
        {
            //reset jump
            airbourne = false;
            used_wall_jump = false;
            used_double_jump = false;

            //start playing sprint particles if still sprinting
            if (speed_mod != 1) particles.Play();

            //ground pound
            if (is_ground_pounding)
            {
                //stop
                is_ground_pounding = false;
                
                //shake camera
                shake_event.Invoke();
                
                //add forces to all enemies in the area
                foreach (enemy enemy in FindObjectsByType<enemy>())
                {
                    if (enemy.isActiveAndEnabled)
                    {
                        //find distance to player
                        float distance = Vector3.Distance(transform.position, enemy.transform.position);
                        
                        //add force if within range
                        if (Math.Abs(distance) <= ground_pound_radius)
                        {
                            if (enemy.transform.position.x < transform.position.x) enemy.rb.AddForce(new Vector2(-ground_pound_knockback, 0)); //send left
                            else enemy.rb.AddForce(new Vector2(ground_pound_knockback, 0)); //send right
                        }
                    }
                }
                
                //play sound
                camera.instance.play_ground_pound();
            }
        }
        else if (collision.gameObject.CompareTag("wall"))
        {
            //enable wall jump
            can_wall_jump = true;
            wall_jump_window = 10;
            used_wall_jump = false;
        }
    }
    
    IEnumerator damage_feedback()
    {
        feedback_running = true;
        
        //play sound
        camera.instance.play_player_damage();
        
        //highlight and wait
        sprite.color = Color.grey;
        yield return new WaitForSeconds(0.005f);
        
        //reset and wait
        sprite.color = original_colour;
        yield return new WaitForSeconds(0.005f);
        feedback_running = false;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("wall"))
        {
            //enable wall jump
            can_wall_jump = true;
            wall_jump_window = 10;
        }
        else if (collision.gameObject.CompareTag("enemy"))
        {
            //take damage
            health -= 1;
            
            //check health
            if (health <= 0)
            {
                //die
                ++deaths;
                upgrades.instance.show_end_screen();
                
                //play sound
                camera.instance.play_player_die();
            }
            else
            {
                //update bar, flash sprite
                in_game_ui.instance.update_health_bar();
                if (!feedback_running) StartCoroutine(damage_feedback());
            }
        }
        //keep jump enabled - prevents the player not being able to jump if moved off the floor by other forces
        else if (collision.gameObject.CompareTag("floor") && rb.linearVelocity.y <= 0) airbourne = false;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        //set airbourne if player leaves the floor from any force
        if (collision.gameObject.CompareTag("floor")) airbourne = true;
    }

    //must be stay to give the sword a chance to delete the bullet first
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("bullet"))
        {
            //destroy bullet, take damage
            Destroy(collision.gameObject);
            health -= 10;
            
            //check health
            if (health <= 0)
            {
                //die
                ++deaths; 
                upgrades.instance.show_end_screen();
                
                //play sound
                camera.instance.play_player_die();
            }
            else
            {
                //update ui, flash sprite
                in_game_ui.instance.update_health_bar();
                if (!feedback_running) StartCoroutine(damage_feedback());
            }
        }
    }
}
