using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public enum EnemyType {NORMAL, SPIDER, GUN};

public class enemy : MonoBehaviour
{
    public float speed;
    public float health = 2;

    private ParticleSystem particles;
    private SpriteRenderer sprite;
    
    //scaling and speed
    public float max_scale = 2.0f;
    public float min_scale = 0.5f;
    private float speed_mod = 1.0f;
    public bool randomise_scale = true;
    
    public int money_to_drop = 5;

    public EnemyType type = EnemyType.NORMAL;
    
    //spider details
    //move down, speed decreases
    //when at bottom point of movement, apply a small force upwards and detatch the string
    //let enemy fall to ground
    //apply large force in direction of player every 1 or so seconds
    
    //use y = (h(x - t))^2 where t is the time taken to reach bottom point, x is current time, h is descent height
    public float initial_descent_time = 1.0f;
    public float descent_height = 5.0f;
    public float upwards_force = 1000.0f;
    private bool on_string = true;
    private float start_time = 0.0f;
    private float starting_y = 0.0f;
    private SpriteRenderer string_sprite;
    public float string_speed = 2.0f;
    public float move_interval = 1.0f;
    public float move_force = 5.0f;
    private bool move_wait = false;
    [NonSerialized] public Rigidbody2D rb;
    
    //enemy 3 details
    //move up out of the ground
    public float shot_rate;
    public float initial_ascent_speed = 5.0f;
    public bullet bullet;
    private bool is_ascending = true;
    private bool shoot_wait = true;
    public float push_back_force = 80;
    
    
    //jump stuff
    public float jump_force = 200.0f;
    public float jump_cooldown = 1.0f;
    private bool can_jump = true;

    public float max_x_vel = 5.0f;

    
    //for spider enemies, start hidden
    //show once the first position is calculated
    //to prevent them from briefly appearing in the wrong location
    private bool spider_enable_pending = false;
    
    void Start()
    {
        //randomise scale
        if (randomise_scale)
        {
            float random_scale = Random.Range(min_scale, max_scale);
            transform.localScale = new Vector3(random_scale, random_scale, 1);
            speed_mod = max_scale - random_scale + min_scale;
            
            //check this
            if (speed_mod < 0.5f) speed_mod = 0.5f;
            
            if (random_scale > 1.2f) health *= 2;
        }

        sprite = GetComponentInChildren<SpriteRenderer>();
        
        start_time = Time.time;
        starting_y = transform.position.y;
        if (type == EnemyType.SPIDER)
        {
            foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>())
            {
                if (sprite.gameObject.CompareTag("enemy2_string")) string_sprite = sprite;
            }


            string_sprite.enabled = false;
            sprite.enabled = false;
            spider_enable_pending = true;
        }

        rb = GetComponent<Rigidbody2D>();

        if (type == EnemyType.GUN) GetComponent<BoxCollider2D>().enabled = false;

        particles = GetComponent<ParticleSystem>();
        

        spawn_timestamp = Time.time;
        
        //Debug.Log("enemy created with health " + health + " and type " + type);
    }

    IEnumerator shoot_player()
    {
        shoot_wait = true;
        bullet new_bullet = Instantiate(bullet.gameObject, transform.position, transform.rotation).GetComponent<bullet>();
        new_bullet.target = (player.instance.transform.position - transform.position).normalized;
        
        yield return new WaitForSeconds(shot_rate);
        shoot_wait = false;
    }
    
    IEnumerator move_spider()
    {
        move_wait = true;
        //Debug.Log("player x is " + player.instance.transform.position.x + ", x is " + transform.position.x);
        if (player.instance.transform.position.x < transform.position.x)
        {
            //move left
            rb.AddForce(new Vector2(-move_force, 0));
        }
        else
        {
            rb.AddForce(new Vector2(move_force, 0));
        }
        yield return new WaitForSeconds(move_interval);
        move_wait = false;
    }

    IEnumerator jump()
    {
        can_jump = false;
        rb.AddForce(new Vector2(0, jump_force));
        yield return new WaitForSeconds(jump_cooldown);
        can_jump = true;
    }
    
    void Update()
    {
        switch (type)
        {
            case EnemyType.NORMAL:
                if (player.instance.transform.position.x - transform.position.x >= 0) rb.AddForce(new Vector2(speed * speed_mod * Time.deltaTime, 0)); //move right
                else rb.AddForce(new Vector2(-speed * speed_mod * Time.deltaTime, 0)); //move left
                break;
            
            case EnemyType.SPIDER:
                //if on string, calculate the new y based on time and x
                //if x > t, off string
                float time_passed = Time.time - start_time;
                
                if (on_string)
                {
                    float y = (descent_height * (time_passed - initial_descent_time)) * (descent_height * (time_passed - initial_descent_time));
                    transform.position = new Vector3(transform.position.x, starting_y - (descent_height - (y)), transform.position.z);
                    
                    if (time_passed > initial_descent_time)
                    {
                        on_string = false;
                        rb.bodyType = RigidbodyType2D.Dynamic;
                        rb.AddForce(new Vector2(0, upwards_force));
                    }
                }
                else
                {
                    //move string up
                    if (string_sprite.transform.position.y < 8) string_sprite.transform.position += new Vector3(0.0f, string_speed * Time.deltaTime, 0.0f);
                    else if (string_sprite.enabled) string_sprite.enabled = false;
                    
                    //move towards player
                    if (!move_wait) StartCoroutine(move_spider());
                }


                if (spider_enable_pending)
                {
                    string_sprite.enabled = true;
                    sprite.enabled = true;
                    spider_enable_pending = false;
                }
                
                break;
            
            case EnemyType.GUN:
                if (is_ascending)
                {
                    transform.position += new Vector3(0, initial_ascent_speed * Time.deltaTime, 0);
                    if (transform.position.y >= player.instance.transform.position.y + 3)
                    {
                        is_ascending = false;
                        rb.bodyType = RigidbodyType2D.Dynamic;
                        GetComponent<BoxCollider2D>().enabled = true;
                        StartCoroutine(shoot_player());
                    }
                }
                else
                {
                    //shoot at player
                    if (!shoot_wait) StartCoroutine(shoot_player());
                    
                    //dodge
                    if (Math.Abs(player.instance.transform.position.x - transform.position.x) < 2.0f)
                    {
                        if (player.instance.transform.position.x > transform.position.x)
                        {
                            //left
                            rb.AddForce(new Vector2(-push_back_force, 0));
                        }
                        else rb.AddForce(new Vector2(push_back_force, 0));
                    }
                }
                break;
        }
        
        //jump check
        if (Math.Abs(rb.linearVelocityX) < 0.2f && can_jump)
        {
            StartCoroutine(jump());
        }

        if (Math.Abs(rb.linearVelocityX) > max_x_vel)
        {
            if (rb.linearVelocityX < 0) rb.linearVelocityX = -max_x_vel;
            else rb.linearVelocityX = max_x_vel;
        }

        if (!has_been_on_screen)
        {
            if (transform.position.x > camera.instance.transform.position.x - camera.instance.world_width &&
                transform.position.x < camera.instance.transform.position.x + camera.instance.world_width)
            {
                has_been_on_screen = true;
            }
            
            //time check
            if (Time.time >= spawn_timestamp + max_offscreen_time / 2)
            {
                Debug.Log("---------despawned");
                if(type == EnemyType.NORMAL) spawner.instance.enemy_pool.Release(this);
                else Destroy(gameObject);
            }
        }
        else
        {
            //if off screen, and flag not set, set timestamp
            if (!is_off_screen &&
                (transform.position.x < camera.instance.transform.position.x - camera.instance.world_width ||
                 transform.position.x > camera.instance.transform.position.x + camera.instance.world_width))
            {
                //gone back off screen
                is_off_screen = true;
                left_screen_timestamp = Time.time;
            }
            else if (is_off_screen)
            {
                Debug.Log("offscreen");
                //if still off screen, check if it is back on screen
                //otherwise update and compare the timestamp
                if (transform.position.x > camera.instance.transform.position.x - camera.instance.world_width &&
                    transform.position.x < camera.instance.transform.position.x + camera.instance.world_width)
                {
                    is_off_screen = false;
                }
                else
                {
                    //Debug.Log("checking timestamp, is " + (Time.time - left_screen_timestamp));
                    if (Time.time - left_screen_timestamp >= max_offscreen_time)
                    {
                        //despawn
                        Debug.Log("---------despawned");
                        if(type == EnemyType.NORMAL) spawner.instance.enemy_pool.Release(this);
                        else Destroy(gameObject);
                    }
                }
            }
        }
        //if an enemy has been off screen after appearing at least once for longer than a few seconds, despawn the enemy
        //or if an enemy has never been seen but has been on for more than 6 seconds, despawn
    }
    //can be offscreen for 3 seconds before despawning
    public void reset()
    {
        //FIX THIS
        health = 2;
        if (sprite) sprite.color = Color.red;
        has_been_on_screen = false;
        is_off_screen = false;
        spawn_timestamp = Time.time;
    }
    
    public float max_offscreen_time = 3.0f;
    private bool has_been_on_screen = false;
    private bool is_off_screen = false;
    private float left_screen_timestamp = 0.0f;
    private float spawn_timestamp = 0.0f;

    private bool feedback_running = false;
    
    public IEnumerator damage_feedback()
    {
        feedback_running = true;
        //Get base details
        Color base_color = sprite.color;
        
        //Highlight and wait
        sprite.color = Color.grey;
        yield return new WaitForSeconds(0.1f);
        
        //Reset and wait
        sprite.color = base_color;
        yield return new WaitForSeconds(0.1f);

        feedback_running = false;
    }

    //lose health on sword collision
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("sword"))
        {
            //Debug.Log("hit, taken " + player.instance.attack + " damage, type was " + type);
            health -= player.instance.attack;
            if (health <= 0)
            {
                player.instance.defeat_enemy();
                in_game_ui.instance.update_enemy_bar();
                
                //FIX THIS
                if(type == EnemyType.NORMAL) spawner.instance.enemy_pool.Release(this);
                else Destroy(gameObject);
                
                for (int i = 0; i < money_to_drop; ++i)
                {
                    money new_money = spawner.instance.money_pool.Get();
                    new_money.transform.position = transform.position;
                    
                    //add a random force to the rigidbody
                    new_money.GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-1000.0f, 1000.0f), Random.Range(0.0f, 500.0f)));
                    new_money.start_delay();
                }
                
                camera.instance.play_enemy_die();
            }
            else
            {
                camera.instance.play_enemy_damage();
                
                //emit particles
                particles.Play();
                if(!feedback_running) StartCoroutine(damage_feedback());
                
                //send back
                float x_knockback = 100.0f;
                float y_knockback = 0.0f;
                if (speed_mod > 1.5f) x_knockback *= 2.0f;
                
                //extra if the sword was spinning or stabbing or launching
                if (player.instance.sword.is_sword_spinning) x_knockback += player.instance.sword.extra_knockback;
                else if (player.instance.sword.is_stabbing) x_knockback += player.instance.sword.stab_knockback;
                else if (player.instance.sword.is_launching)
                {
                    x_knockback = 0;
                    y_knockback += player.instance.sword.launch_knockback;
                }
                
                if (player.instance.get_facing_dir() == FacingDir.RIGHT) x_knockback *= -1.0f;
                GetComponent<Rigidbody2D>().AddForce(new Vector3(-x_knockback, y_knockback, 0));
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("player") && player.instance.is_ground_pounding)
        {
            health -= 1;
            if (health <= 0)
            {
                player.instance.defeat_enemy();
                in_game_ui.instance.update_enemy_bar();
                
                //FIX THIS
                if(type == EnemyType.NORMAL) spawner.instance.enemy_pool.Release(this);
                else Destroy(gameObject);
                
                for (int i = 0; i < money_to_drop; ++i)
                {
                    money new_money = spawner.instance.money_pool.Get();
                    new_money.transform.position = transform.position;
                    
                    //add a random force to the rigidbody
                    new_money.GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-1000.0f, 1000.0f), Random.Range(0.0f, 500.0f)));
                    new_money.start_delay();
                }
                
                camera.instance.play_enemy_die();
            }
            else
            {
                camera.instance.play_enemy_damage();
                
                particles.Play();
                if(!feedback_running) StartCoroutine(damage_feedback());
                
                //add force
                if (player.instance.transform.position.x > transform.position.x)
                {
                    //move left
                    transform.position -= new Vector3(1, 0, 0);
                    rb.AddForce(new Vector2(-player.instance.ground_pound_knockback, 0));
                }
                else
                {
                    transform.position += new Vector3(1, 0, 0);
                    rb.AddForce(new Vector2(player.instance.ground_pound_knockback, 0));
                }
            }
        }
    }
}