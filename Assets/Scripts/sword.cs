using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class sword : MonoBehaviour
{
    //general
    public float start_angle = 0.0f;
    public float end_angle = 180.0f;
    public float speed = 1.0f;
    private bool attacking = false;
    
    private FacingDir dir = FacingDir.RIGHT;
    [SerializeField] private SpriteRenderer sprite;
    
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
    
    //stab
    public bool can_stab = false;
    public float stab_speed = 10.0f;
    [NonSerialized] public bool is_stabbing = false;
    private float stab_start_time = 0.0f;
    private float stab_start_x = 0.0f;
    public float stab_sharpness = 1.0f;
    private float stab_time = 0.5f;
    public float stab_knockback = 300.0f;
    
    //launch
    public bool can_launch = false;
    public float launch_speed = 10.0f;
    public float launch_knockback = 1000.0f;
    public float launch_height = 2.0f;
    private float launch_travelled = 0.0f;
    [NonSerialized] public bool is_launching = false;
    
    //teleport
    public bool can_teleport = false;
    [NonSerialized] public bool teleport_started = false;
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
    private bool teleport_selection_horizontal_change_pending = false;

    //controller checks - only used if a controller is connected at startup
    private bool check_controller_for_launch()
    {
        //check for up direction
        if (canvas_control.instance.use_controller) return Gamepad.current.leftStick.up.isPressed || Gamepad.current.dpad.up.isPressed;
        return false;
    }

    private bool check_controller_for_stab()
    {
        //check for left or right direction
        if (canvas_control.instance.use_controller)
            return Gamepad.current.leftStick.left.isPressed ||
                   Gamepad.current.dpad.left.isPressed ||
                   Gamepad.current.leftStick.right.isPressed ||
                   Gamepad.current.dpad.right.isPressed;
        return false;
    }

    private bool check_controller_for_spinstart()
    {
        //check for attack release
        if (canvas_control.instance.use_controller) return Gamepad.current.buttonWest.wasReleasedThisFrame;
        return false;
    }

    private void check_controller_for_teleport_dir()
    {
        if (canvas_control.instance.use_controller)
        {
            //update sword direction before teleporting
            if (Gamepad.current.leftStick.up.wasPressedThisFrame ||
                Gamepad.current.dpad.up.wasPressedThisFrame)
            {
                //up
                transform.eulerAngles = new Vector3(0, 0, 0);
                teleport_selection_horizontal_change_pending = true;
            }
            else if (Gamepad.current.leftStick.down.wasPressedThisFrame ||
                     Gamepad.current.dpad.down.wasPressedThisFrame)
            {
                //down
                transform.eulerAngles = new Vector3(0, 0, 180);
                teleport_selection_horizontal_change_pending = true;
            }
            //left and right only once, remaining rotation is done by the player
            else if ((Gamepad.current.leftStick.left.wasPressedThisFrame ||
                     Gamepad.current.dpad.left.wasPressedThisFrame) && teleport_selection_horizontal_change_pending)
            {
                //left
                transform.eulerAngles = new Vector3(0, 0, 90);
                teleport_selection_horizontal_change_pending = false;
            }
            else if ((Gamepad.current.leftStick.right.wasPressedThisFrame ||
                      Gamepad.current.dpad.right.wasPressedThisFrame) && teleport_selection_horizontal_change_pending)
            {
                //right
                transform.eulerAngles = new Vector3(0, 0, 270);
                teleport_selection_horizontal_change_pending = false;
            }
        }
    }

    private bool check_controller_for_teleport_start()
    {
        //check for right shoulder
        if (canvas_control.instance.use_controller) return Gamepad.current.rightShoulder.isPressed;
        return false;
    }
    
    private void check_controller_for_teleport_keystate()
    {
        //check for any direction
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
        //check for no directions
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
        //check for attack down
        if (canvas_control.instance.use_controller) return Gamepad.current.buttonWest.isPressed;
        return false;
    }

    private bool check_controller_for_spinwait_up()
    {
        //check for attack up
        if (canvas_control.instance.use_controller) return Gamepad.current.buttonWest.wasReleasedThisFrame;
        return false;
    }

    private void set_sword_direction(float angle)
    {
        //set sword direction
        switch (dir)
        {
            case FacingDir.LEFT: transform.eulerAngles = new Vector3(0, 0, angle); break; //left
            case FacingDir.RIGHT: transform.eulerAngles = new Vector3(0, 0, -angle); break; //right
        }
    }
    
    //attack
    public void attack()
    {
        //only when not already attacking
        if (!attacking)
        {
            //check launch first
            if (can_launch && !is_launching && (Keyboard.current.upArrowKey.isPressed || check_controller_for_launch()))
            {
                //launch, enable sword
                is_launching = true;
                sprite.enabled = true;
                GetComponentInChildren<BoxCollider2D>().enabled = true;
                
                //set direction
                set_sword_direction(90);
            }
            //check stab
            else if (can_stab && !is_stabbing &&
                     (Keyboard.current.leftArrowKey.isPressed ||
                      Keyboard.current.rightArrowKey.isPressed ||
                      check_controller_for_stab()))
            {
                //stab, enable sword
                is_stabbing = true;
                stab_start_time = Time.time;
                stab_start_x = player.instance.transform.position.x;
                sprite.enabled = true;
                GetComponentInChildren<BoxCollider2D>().enabled = true;
                
                //set direction
                set_sword_direction(90);
            }
            //normal attack
            else if (!is_stabbing && !is_launching)
            {
                //attack, enable sword
                attacking = true;
                sprite.enabled = true;
                GetComponentInChildren<BoxCollider2D>().enabled = true;
                
                //set direction
                set_sword_direction(start_angle);

                //start charging spin
                if (can_sword_spin)
                {
                    spin_hold_start_time = Time.time;
                    spin_waiting = true;
                }
            }
            
            //play sound
            camera.instance.play_sword();
        }
    }
    
    public void teleport()
    {
        if (can_teleport)
        {
            //teleport, enable sword
            teleport_started = true;
            sprite.enabled = true;
            set_sword_direction(90);
        }
    }
    
    void Start()
    {
        //disable sword
        sprite.enabled = false;
        GetComponentInChildren<BoxCollider2D>().enabled = false;
        
        //get player dir
        dir = GetComponentInParent<player>().get_facing_dir();
        set_sword_direction(start_angle);

        //calculate total spin for sword spin
        total_spin_amount = spin_rotations * 360;
    }

    //flash player for sword spin
    IEnumerator ready_flash()
    {
        flash_wait = true;
        
        //highlight player, wait
        player.instance.sprite.color = Color.lightBlue;
        yield return new WaitForSeconds(0.2f);
        
        //reset, wait
        player.instance.sprite.color = player.instance.original_colour;
        yield return new WaitForSeconds(0.2f);
        flash_wait = false;
    }
    
    void Update()
    {
        //spin
        if (spin_ready)
        {
            if (Keyboard.current.zKey.wasReleasedThisFrame || check_controller_for_spinstart())
            {
                //attack released, start spinning, enable sword
                spin_ready = false;
                is_sword_spinning = true;
                sprite.enabled = true;
                GetComponentInChildren<BoxCollider2D>().enabled = true;

                //set direction
                set_sword_direction(start_angle);

                //increase scale
                transform.localScale += new Vector3(0.0f, length_increase, 0.0f);
                
                //play sound
                camera.instance.play_sword_spin();
            }
            //otherwise flash
            else if(!flash_wait) StartCoroutine(ready_flash());
        }
        
        //teleport
        if (can_teleport && teleport_started)
        {
            //show last entered direction with the sword - keyboard
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                //up
                transform.eulerAngles = new Vector3(0, 0, 0);
                teleport_selection_horizontal_change_pending = true;
            }
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            {
                //down
                transform.eulerAngles = new Vector3(0, 0, 180);
                teleport_selection_horizontal_change_pending = true;
            }
            else if (Keyboard.current.leftArrowKey.wasPressedThisFrame && teleport_selection_horizontal_change_pending)
            {
                //left
                transform.eulerAngles = new Vector3(0, 0, 90);
                teleport_selection_horizontal_change_pending = false;
            }
            else if (Keyboard.current.rightArrowKey.wasPressedThisFrame && teleport_selection_horizontal_change_pending)
            {
                //right
                transform.eulerAngles = new Vector3(0, 0, 270);
                teleport_selection_horizontal_change_pending = false;
            }
            //do the same with controller if connected
            check_controller_for_teleport_dir();
            
            //check directional inputs
            //the last one to be released will be used
            if (Keyboard.current.vKey.isPressed || check_controller_for_teleport_start())
            {
                if (!direction_key_pressed)
                {
                    //no directions pressed, get inputs
                    key_states[0] = Keyboard.current.upArrowKey.isPressed;
                    key_states[1] = Keyboard.current.downArrowKey.isPressed;
                    key_states[2] = Keyboard.current.leftArrowKey.isPressed;
                    key_states[3] = Keyboard.current.rightArrowKey.isPressed;
                    check_controller_for_teleport_keystate();

                    //next stage if any are pressed
                    if (key_states[0] || key_states[1] || key_states[2] || key_states[3]) direction_key_pressed = true;
                }
                else
                {
                    //check if all inputs are released
                    //if so, use the first true key found in the array as the direction
                    if (!Keyboard.current.upArrowKey.isPressed &&
                        !Keyboard.current.downArrowKey.isPressed &&
                        !Keyboard.current.leftArrowKey.isPressed &&
                        !Keyboard.current.rightArrowKey.isPressed &&
                        !check_controller_for_teleport_keyup())
                    {
                        //all inputs released
                        //get fist active
                        int direction_to_use = 0;
                        foreach (bool state in key_states)
                        {
                            if (state) break;
                            ++direction_to_use;
                        }

                        //start teleport
                        teleport_started = false;
                        direction_key_pressed = false;
                        teleport_ready = true;
                        teleport_direction = direction_to_use;
                    }
                }
            }
            else
            {
                //teleport released early, cancel action
                teleport_started = false;
                direction_key_pressed = false;
                for (int i = 0; i < key_states.Length; i++) key_states[i] = false;
                sprite.enabled = false;
            }
        }
    }

    void check_spin()
    {
        //spin charging
        if (can_sword_spin && spin_waiting)
        {
            Debug.Log((!Keyboard.current.zKey.isPressed).ToString()  + (check_controller_for_spinwait_up()).ToString());
            if ((Keyboard.current.zKey.isPressed || check_controller_for_spinwait_down()) && Time.time >= spin_hold_start_time + sword_spin_wait)
            {
                //attack held for long enough, spin ready
                spin_ready = true;
                spin_waiting = false;
            }
            //otherwise released early
            
            else if(Keyboard.current.zKey.wasReleasedThisFrame || check_controller_for_spinwait_up()) spin_waiting = false;
        }

        //spinning
        if (is_sword_spinning)
        {
            if (amount_spun < total_spin_amount)
            {
                //spin - rotate sword
                amount_spun += spin_speed;
                transform.eulerAngles = new Vector3(0, 0, -amount_spun);
            }
            else
            {
                //full rotation spun, disable sword
                amount_spun = 0.0f;
                is_sword_spinning = false;
                sprite.enabled = false;
                GetComponentInChildren<BoxCollider2D>().enabled = false;
                
                //reset scale
                transform.localScale -= new Vector3(0.0f, length_increase, 0.0f);
                
                //reset colour
                player.instance.sprite.color = player.instance.original_colour;
            }
        }
    }

    void check_stab()
    {
        //stab
        if (is_stabbing)
        {
            //use x = (sharpness(time passed - time))^2
            float time_passed = Time.time - stab_start_time;

            //calculate x
            float x = (stab_sharpness * (time_passed - stab_time)) * (stab_sharpness * (time_passed - stab_time));
            
            //move player
            if (dir == FacingDir.LEFT) player.instance.transform.position -= new Vector3(x, 0.0f, 0.0f);
            else player.instance.transform.position += new Vector3(x, 0.0f, 0.0f);

            if (time_passed >= stab_time)
            {
                //stab end, disable sword
                sprite.enabled = false;
                GetComponentInChildren<BoxCollider2D>().enabled = false;
                is_stabbing = false;
            }
        }
    }

    void check_launch()
    {
        //launch
        if (is_launching)
        {
            if (launch_travelled < launch_height)
            {
                //move player up
                launch_travelled += launch_speed * Time.deltaTime;
                player.instance.transform.position += new Vector3(0.0f, launch_speed * Time.deltaTime, 0.0f);

                if (launch_travelled >= launch_height)
                {
                    //height met, disable sword
                    sprite.enabled = false;
                    GetComponentInChildren<BoxCollider2D>().enabled = false;
                }
            }
            else if (!player.instance.airbourne)
            {
                //wait for player to hit ground before launching again
                is_launching = false;
                launch_travelled = 0.0f;
            }
        }
    }

    void check_teleport()
    {
        //teleport
        if (teleport_ready)
        {
            Vector3 ray_dir = new Vector3(1, 0, 0);
            
            //get direction
            switch (teleport_direction)
            {
                case 0: ray_dir = new Vector3(0, 1, 0); break; //up
                case 1: ray_dir = new Vector3(0, -1, 0); break; //down
                case 2: ray_dir = new Vector3(-1, 0, 0); break; //left
                case 3: ray_dir = new Vector3(1, 0, 0); break; //right
            }
            
            //cast ray - using raycast all to get the next hit after the player
            RaycastHit2D[] ray = Physics2D.RaycastAll(transform.position, ray_dir, teleport_range);
            if (ray.Length > 1)
            {
                //only teleport if the hit was a wall
                if(ray[1] && !ray[1].collider.CompareTag("enemy") && !ray[1].collider.CompareTag("bullet"))
                {
                    //move player, play sound
                    player.instance.transform.position = ray[1].point;
                    camera.instance.play_teleport();
                }
            }
            
            //end teleport
            sprite.enabled = false;
            teleport_ready = false;
        }
    }
    
    private void FixedUpdate()
    {
        //attack
        if (attacking)
        {
            bool end_attack = false;
            //move sword in direction facing
            switch (dir)
            {
                //left
                case FacingDir.LEFT:
                    transform.eulerAngles += new Vector3(0, 0, speed);
                    
                    //end when end angle reached
                    if (transform.eulerAngles.z > end_angle) end_attack = true;
                    break;
                
                //right
                case FacingDir.RIGHT:
                    transform.eulerAngles -= new Vector3(0, 0, speed);
                    
                    //end when end angle reached
                    if (360 - transform.eulerAngles.z > end_angle) end_attack = true;
                    break;
            }
            
            if (end_attack)
            {
                //end attack, disable sword
                attacking = false; 
                sprite.enabled = false;
                GetComponentInChildren<BoxCollider2D>().enabled = false;
            }
        }
        else if(!is_stabbing)
        {
            //only get direction while not stabbing - stab should not change direction
            dir = GetComponentInParent<player>().get_facing_dir();
        }
        
        //spin
        check_spin();
        
        //stab
        check_stab();
        
        //launch
        check_launch();

        //teleport
        check_teleport();
    }

    //stop attacking if sword hits a wall
    public void cancel_attack()
    {
        //disable sword
        sprite.enabled = false;
        GetComponentInChildren<BoxCollider2D>().enabled = false;
    }
}