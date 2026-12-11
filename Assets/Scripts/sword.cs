using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class sword : MonoBehaviour
{
    public float start_angle = 0.0f;
    public float end_angle = 180.0f;
    public float speed = 1.0f;
    private bool attacking = false;
    private FacingDir dir = FacingDir.RIGHT;
    private SpriteRenderer sprite;
    
    //sword spin
    public bool can_sword_spin = false;
    public float sword_spin_wait = 2.0f;
    private bool spin_waiting = false;
    private float spin_hold_start_time = 0.0f;
    public float spin_speed = 25.0f;
    [NonSerialized] public bool is_sword_spinning = false;
    public float spin_rotations = 2.0f;
    private float total_spin_amount = 0.0f;
    private float amount_spun = 0.0f;
    public float length_increase = 0.2f;
    public float extra_knockback = 200.0f;
    private bool spin_ready = false;
    
    private bool flash_wait = false;
    private Color original_player_colour;
    
    //stab stuff
    public bool can_stab = false;
    public float stab_speed = 10.0f;
    [NonSerialized] public bool is_stabbing = false;
    private float stab_start_time = 0.0f;
    private float stab_start_x = 0.0f;
    public float stab_sharpness = 1.0f;
    private float time = 0.5f;
    public float stab_knockback = 300.0f;
    
    //launch stuff
    public bool can_launch = false;
    public float launch_speed = 10.0f;
    public float launch_knockback = 1000.0f;
    public float launch_height = 2.0f;
    private float launch_travelled = 0.0f;
    [NonSerialized] public bool is_launching = false;
    
    void OnAttack()
    {
        if (!attacking)
        {
            //check launch first
            if (can_launch && !is_launching && Keyboard.current.upArrowKey.isPressed)
            {
                player.instance.airbourne = true;
                is_launching = true;
                sprite.enabled = true;
                GetComponentInChildren<BoxCollider2D>().enabled = true;
                
                switch (dir)
                {
                    //use positive
                    case FacingDir.LEFT: transform.eulerAngles = new Vector3(0, 0, 90); break;
                    //use negative
                    case FacingDir.RIGHT: transform.eulerAngles = new Vector3(0, 0, -90); break;
                }
            }
            else if (can_stab && !is_stabbing && (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.rightArrowKey.isPressed))
            {
                is_stabbing = true;
                stab_start_time = Time.time;
                stab_start_x = player.instance.transform.position.x;
                
                sprite.enabled = true;
                GetComponentInChildren<BoxCollider2D>().enabled = true;
                
                switch (dir)
                {
                    //use positive
                    case FacingDir.LEFT: transform.eulerAngles = new Vector3(0, 0, 90); break;
                    //use negative
                    case FacingDir.RIGHT: transform.eulerAngles = new Vector3(0, 0, -90); break;
                }
            }
            else
            {
                attacking = true;
                sprite.enabled = true;
                GetComponentInChildren<BoxCollider2D>().enabled = true;
                
                switch (dir)
                {
                    //use positive
                    case FacingDir.LEFT: transform.eulerAngles = new Vector3(0, 0, start_angle); break;
                    //use negative
                    case FacingDir.RIGHT: transform.eulerAngles = new Vector3(0, 0, -start_angle); break;
                }

                if (can_sword_spin)
                {
                    Debug.Log("starting sword spin");
                    spin_hold_start_time = Time.time;
                    spin_waiting = true;
                }
            }
        }
    }
    
    void Start()
    {
        foreach (SpriteRenderer s in GetComponentsInChildren<SpriteRenderer>()) 
            if (s.name == "sword_sprite") sprite = s;
        sprite.enabled = false;
        GetComponentInChildren<BoxCollider2D>().enabled = false;
        
        dir = GetComponentInParent<player>().get_facing_dir();
        
        if(dir == FacingDir.LEFT) transform.eulerAngles = new Vector3(0, 0, start_angle);
        else transform.eulerAngles = new Vector3(0, 0, -start_angle);

        total_spin_amount = spin_rotations * 360;
        original_player_colour = player.instance.sprite.color;
    }

    IEnumerator ready_flash()
    {
        flash_wait = true;
        player.instance.sprite.color = Color.lightBlue;
        yield return new WaitForSeconds(0.2f);
        player.instance.sprite.color = original_player_colour;
        yield return new WaitForSeconds(0.2f);
        flash_wait = false;
    }

    void Update()
    {
        if (spin_ready)
        {
            if (Keyboard.current.zKey.wasReleasedThisFrame)
            {
                spin_ready = false;
                is_sword_spinning = true;

                sprite.enabled = true;
                GetComponentInChildren<BoxCollider2D>().enabled = true;

                switch (dir)
                {
                    //use positive
                    case FacingDir.LEFT: transform.eulerAngles = new Vector3(0, 0, start_angle); break;
                    //use negative
                    case FacingDir.RIGHT: transform.eulerAngles = new Vector3(0, 0, -start_angle); break;
                }

                //increase scale
                transform.localScale += new Vector3(0.0f, length_increase, 0.0f);
            }
            else if(!flash_wait) StartCoroutine(ready_flash());
        }
    }

    private void FixedUpdate()
    {
        if (attacking)
        {
            bool end_attack = false;
            switch (dir)
            {
                case FacingDir.LEFT:
                    transform.eulerAngles += new Vector3(0, 0, speed);
                    if (transform.eulerAngles.z > end_angle) end_attack = true;
                    break;
                
                case FacingDir.RIGHT:
                    transform.eulerAngles -= new Vector3(0, 0, speed);
                    if (360 - transform.eulerAngles.z > end_angle) end_attack = true;
                    break;
            }

            if (end_attack)
            {
                attacking = false; 
                sprite.enabled = false;
                GetComponentInChildren<BoxCollider2D>().enabled = false;
            }
        }
        else if(!is_stabbing)
        {
            dir = GetComponentInParent<player>().get_facing_dir();
        }

        if (can_sword_spin && spin_waiting)
        {
            if (Keyboard.current.zKey.isPressed && Time.time >= spin_hold_start_time + sword_spin_wait)
            {
                spin_ready = true;
                spin_waiting = false;
            }
            else if(!Keyboard.current.zKey.isPressed) spin_waiting = false;
        }

        if (is_sword_spinning)
        {
            if (amount_spun < total_spin_amount)
            {
                //spin
                amount_spun += spin_speed;
                transform.eulerAngles = new Vector3(0, 0, -amount_spun);
            }
            else
            {
                amount_spun = 0.0f;
                is_sword_spinning = false;
                sprite.enabled = false;
                GetComponentInChildren<BoxCollider2D>().enabled = false;
                
                //reset scale
                transform.localScale -= new Vector3(0.0f, length_increase, 0.0f);
            }
        }
        
        //stab
        if (is_stabbing)
        {
            //use x = (sharpness(time passed - time))^2
            float time_passed = Time.time - stab_start_time;

            float x = (stab_sharpness * (time_passed - time)) * (stab_sharpness * (time_passed - time));
            if (dir == FacingDir.LEFT) player.instance.transform.position -= new Vector3(x, 0.0f, 0.0f);
            else player.instance.transform.position += new Vector3(x, 0.0f, 0.0f);

            if (time_passed >= time)
            {
                sprite.enabled = false;
                GetComponentInChildren<BoxCollider2D>().enabled = false;
                is_stabbing = false;
            }
        }
        
        //launch
        if (is_launching)
        {
            //move player up
            if (launch_travelled < launch_height)
            {
                launch_travelled += launch_speed * Time.deltaTime;
                player.instance.transform.position += new Vector3(0.0f, launch_speed * Time.deltaTime, 0.0f);

                if (launch_travelled >= launch_height)
                {
                    sprite.enabled = false;
                    GetComponentInChildren<BoxCollider2D>().enabled = false;
                }
            }
            else if (!player.instance.airbourne)
            {
                Debug.Log("hit ground after launch");
                //wait for player to hit ground
                is_launching = false;
                launch_travelled = 0.0f;
            }
        }
    }
}