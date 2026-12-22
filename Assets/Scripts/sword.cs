using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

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
    public float spin_knockback = 300.0f;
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
    
    //teleport stuff
    //this currently works by tapping a single directional key while holding down v
    //could be improved by holding v, having to hold down any 1 or 2 directional keys, then releasing v
    public bool can_teleport = false;
    [NonSerialized] public bool teleport_started = false;
    //public float teleport_time_limit = 3.0f;
    //add a cooldown
    private bool[] key_states =
    {
        false, //up
        false, //down
        false, //left
        false //right
    };

    private bool direction_key_pressed = false;
    private bool teleport_ready = false;
    private int teleport_direction = 0;
    public float teleport_range = 8.0f;

    private bool check_controller_for_launch()
    {
        if (canvas_control.instance.use_controller) return Gamepad.current.leftStick.up.isPressed || Gamepad.current.dpad.up.isPressed;
        return false;
    }

    private bool check_controller_for_stab()
    {
        if (canvas_control.instance.use_controller)
            return Gamepad.current.leftStick.left.isPressed ||
                   Gamepad.current.dpad.left.isPressed ||
                   Gamepad.current.leftStick.right.isPressed ||
                   Gamepad.current.dpad.right.isPressed;
        return false;
    }

    private bool check_controller_for_spinstart()
    {
        if (canvas_control.instance.use_controller) return Gamepad.current.buttonWest.wasReleasedThisFrame;
        return false;
    }

    private void check_controller_for_teleport_dir()
    {
        if (canvas_control.instance.use_controller)
        {
            if (Gamepad.current.leftStick.up.wasPressedThisFrame ||
                Gamepad.current.dpad.up.wasPressedThisFrame)
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
                teleport_selection_horizontal_change_pending = true;
            }
            else if (Gamepad.current.leftStick.down.wasPressedThisFrame ||
                     Gamepad.current.dpad.down.wasPressedThisFrame)
            {
                transform.eulerAngles = new Vector3(0, 0, 180);
                teleport_selection_horizontal_change_pending = true;
            }
            else if ((Gamepad.current.leftStick.left.wasPressedThisFrame ||
                     Gamepad.current.dpad.left.wasPressedThisFrame) && teleport_selection_horizontal_change_pending)
            {
                transform.eulerAngles = new Vector3(0, 0, 90);
                teleport_selection_horizontal_change_pending = false;
            }
            else if ((Gamepad.current.leftStick.right.wasPressedThisFrame ||
                      Gamepad.current.dpad.right.wasPressedThisFrame) && teleport_selection_horizontal_change_pending)
            {
                transform.eulerAngles = new Vector3(0, 0, 270);
                teleport_selection_horizontal_change_pending = false;
            }
        }
    }

    private bool check_controller_for_teleport_start()
    {
        if (canvas_control.instance.use_controller) return Gamepad.current.rightShoulder.isPressed;
        return false;
    }
    
    private void check_controller_for_teleport_keystate()
    {
        if (canvas_control.instance.use_controller)
        {
            key_states[0] = (Gamepad.current.leftStick.up.isPressed || Gamepad.current.dpad.up.isPressed);
            key_states[1] = (Gamepad.current.leftStick.down.isPressed || Gamepad.current.dpad.down.isPressed);
            key_states[2] = (Gamepad.current.leftStick.left.isPressed || Gamepad.current.dpad.left.isPressed);
            key_states[3] = (Gamepad.current.leftStick.right.isPressed || Gamepad.current.dpad.right.isPressed);
        }
    }

    private bool check_controller_for_teleport_keyup()
    {
        if (canvas_control.instance.use_controller)
        {
            return !Gamepad.current.leftStick.up.isPressed &&
                    !Gamepad.current.dpad.up.isPressed &&
                    !Gamepad.current.leftStick.down.isPressed &&
                    !Gamepad.current.dpad.down.isPressed &&
                    !Gamepad.current.leftStick.left.isPressed &&
                    !Gamepad.current.dpad.left.isPressed &&
                    !Gamepad.current.leftStick.right.isPressed &&
                    !Gamepad.current.dpad.right.isPressed;
        }
        return false;
    }

    private bool check_controller_for_spinwait_down()
    {
        if (canvas_control.instance.use_controller) return Gamepad.current.buttonWest.isPressed;
        return false;
    }

    private bool check_controller_for_spinwait_up()
    {
        if (canvas_control.instance.use_controller) return !Gamepad.current.buttonWest.isPressed;
        return false;
    }
    
    
    
    public void attack()
    {
        Debug.Log("attacking");
        if (!attacking)
        {
            //check launch first
            if (can_launch && !is_launching && (Keyboard.current.upArrowKey.isPressed || check_controller_for_launch()))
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
            else if (can_stab && !is_stabbing &&
                     (Keyboard.current.leftArrowKey.isPressed ||
                      Keyboard.current.rightArrowKey.isPressed ||
                      check_controller_for_stab()))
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
            else if (!is_stabbing && !is_launching)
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
            
            camera.instance.play_sword();
        }
    }

    public void teleport()
    {
        Debug.Log("teleport pressed");
        if (can_teleport)
        {
            teleport_started = true;
            sprite.enabled = true;
            if (dir == FacingDir.LEFT) transform.eulerAngles = new Vector3(0, 0, 90);
            else transform.eulerAngles = new Vector3(0, 0, -90);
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

    private bool teleport_selection_horizontal_change_pending = false;
    
    void Update()
    {
        if (spin_ready)
        {
            if (Keyboard.current.zKey.wasReleasedThisFrame || check_controller_for_spinstart())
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
                
                camera.instance.play_sword_spin();
            }
            else if(!flash_wait) StartCoroutine(ready_flash());
        }
        
        //teleport
        if (can_teleport && teleport_started)
        {
            //show last entered direction with the sword
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
                teleport_selection_horizontal_change_pending = true;
            }
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            {
                transform.eulerAngles = new Vector3(0, 0, 180);
                teleport_selection_horizontal_change_pending = true;
            }
            else if (Keyboard.current.leftArrowKey.wasPressedThisFrame && teleport_selection_horizontal_change_pending)
            {
                transform.eulerAngles = new Vector3(0, 0, 90);
                teleport_selection_horizontal_change_pending = false;
            }
            else if (Keyboard.current.rightArrowKey.wasPressedThisFrame && teleport_selection_horizontal_change_pending)
            {
                transform.eulerAngles = new Vector3(0, 0, 270);
                teleport_selection_horizontal_change_pending = false;
            }
            
            check_controller_for_teleport_dir();
            
            //if v is released, cancel teleport
            //else check arrow keys
            //the last one to be released will be used
            if (Keyboard.current.vKey.isPressed || check_controller_for_teleport_start())
            {
                Debug.Log("started, v held");
                if (!direction_key_pressed)
                {
                    Debug.Log("no direction");
                    key_states[0] = Keyboard.current.upArrowKey.isPressed;
                    key_states[1] = Keyboard.current.downArrowKey.isPressed;
                    key_states[2] = Keyboard.current.leftArrowKey.isPressed;
                    key_states[3] = Keyboard.current.rightArrowKey.isPressed;
                    check_controller_for_teleport_keystate();

                    if (key_states[0] || key_states[1] || key_states[2] || key_states[3]) direction_key_pressed = true;
                }
                else
                {
                    Debug.Log("direction found");
                    //check if all arrow keys have been released
                    //if so, use the first true key found in the array as the direction
                    if (!Keyboard.current.upArrowKey.isPressed &&
                        !Keyboard.current.downArrowKey.isPressed &&
                        !Keyboard.current.leftArrowKey.isPressed &&
                        !Keyboard.current.rightArrowKey.isPressed &&
                        !check_controller_for_teleport_keyup())
                    {
                        Debug.Log("all keys released");
                        int direction_to_use = 0;
                        foreach (bool state in key_states)
                        {
                            if (state)
                            {
                                break;
                            }
                            else ++direction_to_use;
                        }

                        Debug.Log("will use direction " + direction_to_use);
                        teleport_started = false;
                        direction_key_pressed = false;

                        //teleport ready
                        teleport_ready = true;
                        teleport_direction = direction_to_use;
                    }
                }
            }
            else
            {
                teleport_started = false;
                direction_key_pressed = false;
                for (int i = 0; i < key_states.Length; i++) key_states[i] = false;
                sprite.enabled = false;
                Debug.Log("teleport stopped");
            }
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
            if ((Keyboard.current.zKey.isPressed || check_controller_for_spinwait_down()) && Time.time >= spin_hold_start_time + sword_spin_wait)
            {
                spin_ready = true;
                spin_waiting = false;
            }
            else if(!Keyboard.current.zKey.isPressed && check_controller_for_spinwait_up()) spin_waiting = false;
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
                
                //reset colour
                player.instance.sprite.color = original_player_colour;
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

        //teleport
        if (teleport_ready)
        {
            Debug.Log("ready");
            
            switch (teleport_direction)
            {
                case 0: //up
                    ray_dir = new Vector3(0, 1, 0);
                    break;
                
                case 1: //down
                    ray_dir = new Vector3(0, -1, 0);
                    break;
                
                case 2: //left
                    ray_dir = new Vector3(-1, 0, 0);
                    break;
                
                case 3: //right
                    ray_dir = new Vector3(1, 0, 0);
                    break;
            }
            
            RaycastHit2D[] ray = Physics2D.RaycastAll(transform.position, ray_dir, teleport_range);
            if (ray.Length > 1)
            {
                if(ray[1] && !ray[1].collider.CompareTag("enemy") && !ray[1].collider.CompareTag("bullet"))
                {
                    Debug.Log("hit found, name was " + ray[1].collider.name);
                    player.instance.transform.position = ray[1].point;
                    Debug.Log("distance was " + ray[1].distance);
                    
                    camera.instance.play_teleport();
                }
                else Debug.Log("no hit found");
            }
            sprite.enabled = false;
                
            teleport_ready = false;
        }
        Debug.DrawRay(transform.position, ray_dir, Color.red);
    }
    
    Vector3 ray_dir = new Vector3(1, 0, 0);

    public void cancel_attack()
    {
        sprite.enabled = false;
        GetComponentInChildren<BoxCollider2D>().enabled = false;
    }
}