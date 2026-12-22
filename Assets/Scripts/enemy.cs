using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public enum EnemyType {NORMAL, SPIDER, GUN};

public class enemy : MonoBehaviour
{
    //general
    public float speed;
    public float health = 2;
    public int money_to_drop = 5;
    public EnemyType type = EnemyType.NORMAL;
    private Color starting_colour = new Color();
    
    private ParticleSystem particles;
    private SpriteRenderer sprite;
    
    //scaling and speed
    public float max_scale = 2.0f;
    public float min_scale = 0.5f;
    public bool randomise_scale = true;
    public float max_x_vel = 5.0f;
    [SerializeField] private float speed_mod = 1.0f;
    
    //spider details
    //move down, speed decreases
    //when at bottom point of movement, apply a small force upwards and detatch the string
    //let enemy fall to ground
    //apply large force in direction of player every 1 or so seconds
    //use y = (h(x - t))^2 where t is the time taken to reach bottom point, x is current time, h is descent height
    public float initial_descent_time = 1.0f;
    public float descent_height = 5.0f;
    public float upwards_force = 1000.0f;
    public float string_speed = 2.0f;
    public float move_interval = 1.0f;
    public float move_force = 5.0f;
    [NonSerialized] public Rigidbody2D rb;
    
    private SpriteRenderer string_sprite;
    private bool on_string = true;
    private float starting_y = 0.0f;
    private bool move_wait = false;
    
    
    //enemy 3 details
    //move up out of ground
    public float shot_rate;
    public float initial_ascent_speed = 5.0f;
    public bullet bullet;
    public float push_back_force = 80;
    private bool is_ascending = true;
    private bool shoot_wait = true;
    
    //jumping
    public float jump_force = 200.0f;
    public float jump_cooldown = 1.0f;
    private bool can_jump = true;
    
    //despawning
    public float max_offscreen_time = 3.0f;
    private bool has_been_on_screen = false;
    private bool is_off_screen = false;
    private float left_screen_timestamp = 0.0f;
    private float spawn_timestamp = 0.0f;

    //damage feedback
    private bool feedback_running = false;
    
    //for spider enemies, start hidden
    //show once the first position is calculated
    //to prevent them from briefly appearing in the wrong location
    private bool spider_enable_pending = false;
    
    void Start()
    {
        if (randomise_scale)
        {
            //generate a random scale and adjust speed to match
            //the larger the scale, the slower the speed
            float random_scale = Random.Range(min_scale, max_scale);
            transform.localScale = new Vector3(random_scale, random_scale, transform.localScale.z);
            speed_mod = max_scale - random_scale + min_scale;
            if (random_scale > 1.0f) speed_mod *= random_scale;
            
            //double health for larger enemies
            if (random_scale > 1.2f) health *= 2;
        }

        //get main sprite, rigidbody, particles
        sprite = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        particles = GetComponent<ParticleSystem>();
        
        //spider details
        starting_y = transform.position.y;
        if (type == EnemyType.SPIDER)
        {
            //get string sprite
            foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>())
            {
                if (sprite.gameObject.CompareTag("enemy2_string")) string_sprite = sprite;
            }
            
            //hide enemy at initial position
            string_sprite.enabled = false;
            sprite.enabled = false;
            spider_enable_pending = true;
        }
        
        //disable collider for gun enemies
        if (type == EnemyType.GUN) GetComponent<BoxCollider2D>().enabled = false;

        //save colour and start time
        starting_colour = sprite.color;
        spawn_timestamp = Time.time;
    }

    //for enemy 3 - shoot at player
    IEnumerator shoot_player()
    {
        shoot_wait = true;
        
        //make bullet and set direction
        bullet new_bullet = Instantiate(bullet.gameObject, transform.position, transform.rotation).GetComponent<bullet>();
        new_bullet.target = (player.instance.transform.position - transform.position).normalized;
        
        //delay
        yield return new WaitForSeconds(shot_rate);
        shoot_wait = false;
    }
    
    //for enemy 2 - move at player
    IEnumerator move_spider()
    {
        move_wait = true;
        
        //decide move direction
        if (player.instance.transform.position.x < transform.position.x) rb.AddForce(new Vector2(-move_force, 0)); //move left
        else rb.AddForce(new Vector2(move_force, 0)); //move right
        
        //delay
        yield return new WaitForSeconds(move_interval);
        move_wait = false;
    }

    //jump if enemy gets stuck
    IEnumerator jump()
    {
        can_jump = false;
        
        //jump
        rb.AddForce(new Vector2(0, jump_force));
        
        //delay
        yield return new WaitForSeconds(jump_cooldown);
        can_jump = true;
    }

    //check if the enemy is visible to the camera
    private bool check_camera_enter()
    {
        return transform.position.x > camera.instance.transform.position.x - camera.instance.world_width &&
               transform.position.x < camera.instance.transform.position.x + camera.instance.world_width;
    }
    
    void Update()
    {
        //handle movement
        switch (type)
        {
            //move towards the player
            case EnemyType.NORMAL:
                if (player.instance.transform.position.x - transform.position.x >= 0) rb.AddForce(new Vector2(speed * speed_mod * Time.deltaTime, 0)); //move right
                else rb.AddForce(new Vector2(-speed * speed_mod * Time.deltaTime, 0)); //move left
                break;
            
            //descend on the string, detatch, then move at player in fixed intervals
            case EnemyType.SPIDER:
                //if on string, calculate the new y based on time and x
                //if x > t, off string
                float time_passed = Time.time - spawn_timestamp;
                
                if (on_string)
                {
                    //move down - calculate new y based on time
                    //y = (h(x - t))^2
                    float y = (descent_height * (time_passed - initial_descent_time)) * (descent_height * (time_passed - initial_descent_time));
                    transform.position = new Vector3(transform.position.x, starting_y - (descent_height - (y)), transform.position.z);
                    
                    if (time_passed > initial_descent_time)
                    {
                        //fully descended - detatch string and apply small upward force to enemy
                        on_string = false;
                        rb.bodyType = RigidbodyType2D.Dynamic;
                        rb.AddForce(new Vector2(0, upwards_force));
                    }
                }
                else
                {
                    //move string up off screen, hide when finished
                    if (string_sprite.transform.position.y < 8) string_sprite.transform.position += new Vector3(0.0f, string_speed * Time.deltaTime, 0.0f);
                    else if (string_sprite.enabled) string_sprite.enabled = false;
                    
                    //move enemy towards player
                    if (!move_wait) StartCoroutine(move_spider());
                }

                //only show sprites after the first y position has been calculated
                if (spider_enable_pending)
                {
                    string_sprite.enabled = true;
                    sprite.enabled = true;
                    spider_enable_pending = false;
                }
                break;
            
            //move up through the ground, drop to ground then shoot at player
            //moves away from player if they get too close
            case EnemyType.GUN:
                if (is_ascending)
                {
                    //move up
                    transform.position += new Vector3(0, initial_ascent_speed * Time.deltaTime, 0);
                    
                    //stop when high enough above player
                    if (transform.position.y >= player.instance.transform.position.y + 3)
                    {
                        //add to physics simulation
                        is_ascending = false;
                        rb.bodyType = RigidbodyType2D.Dynamic;
                        GetComponent<BoxCollider2D>().enabled = true;
                        
                        //start shooting
                        StartCoroutine(shoot_player());
                    }
                }
                else
                {
                    //shoot at player
                    if (!shoot_wait) StartCoroutine(shoot_player());
                    
                    //dodge if player is too close
                    if (Math.Abs(player.instance.transform.position.x - transform.position.x) < 2.0f)
                    {
                        if (player.instance.transform.position.x > transform.position.x) rb.AddForce(new Vector2(-push_back_force, 0)); //move left
                        else rb.AddForce(new Vector2(push_back_force, 0)); //move right
                    }
                }
                break;
        }
        
        //jump check - used to get up slopes
        if (Math.Abs(rb.linearVelocityX) < 0.2f && can_jump) StartCoroutine(jump());

        //limit speed - needed for smaller enemies
        if (Math.Abs(rb.linearVelocityX) > max_x_vel)
        {
            if (rb.linearVelocityX < 0) rb.linearVelocityX = -max_x_vel; //was going left
            else rb.linearVelocityX = max_x_vel; //was going right
        }

        //despawn logic
        //if the enemy has appeared on screen, give it time before despawning
        //if the enemy has not appeared, despawn after half that interval, as it is unlikely the player will ever see it
        //do not despawn if visible
        if (!has_been_on_screen)
        {
            //check if inside the camera view
            if (check_camera_enter()) has_been_on_screen = true;
            
            //check time for unseen enemy
            if (Time.time >= spawn_timestamp + max_offscreen_time / 2)
            {
                //despawn
                if(type == EnemyType.NORMAL) spawner.instance.enemy_pool.Release(this);
                else Destroy(gameObject);
            }
        }
        else
        {
            //has been on screen, wait slightly longer
            //check if the enemy has left the camera view
            if (!is_off_screen && !check_camera_enter())
            {
                //gone back off screen, start timing again
                is_off_screen = true;
                left_screen_timestamp = Time.time;
            }
            else if (is_off_screen)
            {
                //check if it entered the camera view
                if (check_camera_enter()) is_off_screen = false;
                else
                {
                    //check offscreen time
                    if (Time.time - left_screen_timestamp >= max_offscreen_time)
                    {
                        //despawn
                        if(type == EnemyType.NORMAL) spawner.instance.enemy_pool.Release(this);
                        else Destroy(gameObject);
                    }
                }
            }
        }
    }
    
    //reset for enemy 1, since it uses an object pool
    public void reset(float newhealth)
    {
        //reset health and sprite colour
        health = newhealth;
        if (sprite) sprite.color = starting_colour;
        
        //reset despawn data
        has_been_on_screen = false;
        is_off_screen = false;
        spawn_timestamp = Time.time;
    }
    
    //make sprite flash once when hit
    public IEnumerator damage_feedback()
    {
        feedback_running = true;
        
        //highlight and wait
        sprite.color = Color.grey;
        yield return new WaitForSeconds(0.1f);
        
        //reset and wait
        sprite.color = starting_colour;
        yield return new WaitForSeconds(0.1f);
        feedback_running = false;
    }

    private void die()
    {
        //die
        player.instance.defeat_enemy();
        in_game_ui.instance.update_enemy_bar();
                
        //despawn
        if(type == EnemyType.NORMAL) spawner.instance.enemy_pool.Release(this);
        else Destroy(gameObject);
                
        //drop money
        for (int i = 0; i < money_to_drop; ++i)
        {
            //get money object from pool
            money new_money = spawner.instance.money_pool.Get();
            new_money.transform.position = transform.position;
                    
            //add a random force to the rigidbody and start movement timer
            new_money.GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-1000.0f, 1000.0f), Random.Range(0.0f, 500.0f)));
            new_money.start_delay();
        }
                
        //play sound
        camera.instance.play_enemy_die();
    }
    
    //lose health on sword collision
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("sword"))
        {
            //take damage
            health -= player.instance.attack;
            
            if (health <= 0) die();
            else
            {
                //emit particles and flash
                particles.Play();
                if(!feedback_running) StartCoroutine(damage_feedback());
                
                //calculate knockback
                float x_knockback = 100.0f;
                float y_knockback = 0.0f;
                if (speed_mod > 1.5f) x_knockback *= 2.0f;
                
                //extra if the sword was spinning, stabbing or launching
                if (player.instance.sword.is_sword_spinning) x_knockback += player.instance.sword.spin_knockback;
                else if (player.instance.sword.is_stabbing) x_knockback += player.instance.sword.stab_knockback;
                else if (player.instance.sword.is_launching)
                {
                    //launch up
                    x_knockback = 0;
                    y_knockback += player.instance.sword.launch_knockback;
                }
                
                //calculate knockback direction
                if (player.instance.get_facing_dir() == FacingDir.RIGHT) x_knockback *= -1.0f;
                
                //apply knockback
                GetComponent<Rigidbody2D>().AddForce(new Vector3(-x_knockback, y_knockback, 0));
                
                //play sound
                camera.instance.play_enemy_damage();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //take damage if colliding with the player while ground pound
        if (collision.gameObject.CompareTag("player") && player.instance.is_ground_pounding)
        {
            //take fixed damage
            health -= 2;
            if (health <= 0) die();
            else
            {
                //emit particles and flash sprite
                particles.Play();
                if(!feedback_running) StartCoroutine(damage_feedback());
                
                //add knockback - with an extra force to move out from under player
                if (player.instance.transform.position.x > transform.position.x)
                {
                    //move left
                    transform.position -= new Vector3(1, 0, 0);
                    rb.AddForce(new Vector2(-player.instance.ground_pound_knockback, 0));
                }
                else
                {
                    //move right
                    transform.position += new Vector3(1, 0, 0);
                    rb.AddForce(new Vector2(player.instance.ground_pound_knockback, 0));
                }
                
                //play sound
                camera.instance.play_enemy_damage();
            }
        }
    }
}