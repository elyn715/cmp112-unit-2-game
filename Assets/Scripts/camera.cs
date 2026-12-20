using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class camera : MonoBehaviour
{
    public static camera instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }
    
    public player player;
    private float CAMERA_Z = -60.0f;

    public float x_left_limit = -10.0f;
    public float x_right_limit = 20.0f;
    public float y_player_upper_limit = 5.0f;
    public float y_player_lower_limit = -1.0f;
    
    [NonSerialized] public float world_width;

    //-----------------------------------------------audio stuff
    private AudioSource music;
    private AudioSource player_sfx;
    private AudioSource enemy_sfx;
    public AudioClip footstep;
    public AudioClip sword;
    public AudioClip money;
    public AudioClip player_damage;
    public AudioClip player_die;
    public AudioClip enemy_damage;
    public AudioClip enemy_die;
    public AudioClip teleport;
    public AudioClip ground_pound;
    public AudioClip sword_spin;
    public AudioClip potion;
    
    public AudioClip level_music;
    public AudioClip end_music;
    public AudioClip win_music;

    void Start()
    {
        world_width = GetComponent<Camera>().orthographicSize * GetComponent<Camera>().aspect;
        CAMERA_Z = transform.position.z;

        foreach (AudioSource source in GetComponentsInChildren<AudioSource>())
        {
            if(source.CompareTag("music")) music = source;
            else if(source.CompareTag("player_sfx")) player_sfx = source;
            else if (source.CompareTag("enemy_sfx")) enemy_sfx = source;
        }
    }

    void Update()
    {
        //shaking
        //move left
        //move right
        //move back to start
        if (is_shaking)
        {
            Debug.Log("shaking, left is " + moving_left + ", right is " + moving_right);
            if (moving_left)
            {
                //go left
                transform.position -= new Vector3(shake_speed * Time.deltaTime, 0, 0);

                if (transform.position.x <= shake_start_pos.x - shake_displacement)
                {
                    moving_left = false;
                    moving_right = true;
                }
            }
            else if (moving_right)
            {
                //go right
                transform.position += new Vector3(shake_speed * Time.deltaTime, 0, 0);
                
                if (transform.position.x >= shake_start_pos.x + shake_displacement)
                {
                    moving_right = false;
                }
            }
            else
            {
                //go back and end
                transform.position -= new Vector3(shake_speed * Time.deltaTime, 0, 0);

                if (transform.position.x <= shake_start_pos.x)
                {
                    transform.position = shake_start_pos;
                    is_shaking = false;
                    moving_left = true;
                }
            }
        }
        else
        {
            transform.position = new Vector3(player.transform.position.x, 0, CAMERA_Z);
        
            if(transform.position.x - world_width < x_left_limit) transform.position = new Vector3(x_left_limit + world_width, transform.position.y, transform.position.z);
            else if(transform.position.x + world_width > x_right_limit) transform.position = new Vector3(x_right_limit - world_width, transform.position.y, transform.position.z);
            if (player.transform.position.y >= y_player_upper_limit)
            {
                //set camera y to difference between player y and limit
                transform.position = new Vector3(transform.position.x, player.transform.position.y - y_player_upper_limit, transform.position.z);
            }
            else if(player.transform.position.y <= y_player_lower_limit) transform.position = new Vector3(transform.position.x, player.transform.position.y - y_player_lower_limit, transform.position.z);
        }
    }

    public void shake_event()
    {
        is_shaking = true;
        shake_start_pos = transform.position;
    }

    [NonSerialized] public bool is_shaking = false;
    public float shake_displacement = 0.2f;
    private Vector3 shake_start_pos;
    //will move left first, then set to false, set right
    //will move right, then set to false
    //then move back
    private bool moving_left = true;
    private bool moving_right = false;
    public float shake_speed = 5.0f;
    
    //audio stuff
    //player
    public void play_footstep()
    {
        player_sfx.clip = footstep;
        player_sfx.Play();
    }
    
    public void play_player_damage()
    {
        player_sfx.clip = player_damage;
        player_sfx.Play();
    }

    public void play_player_die()
    {
        player_sfx.clip = player_die;
        player_sfx.Play();
    }
    
    public void play_money()
    {
        player_sfx.clip = money;
        player_sfx.Play();
    }

    public void play_teleport()
    {
        player_sfx.clip = teleport;
        player_sfx.Play();
    }
    
    public void play_sword_spin()
    {
        player_sfx.clip = sword_spin;
        player_sfx.Play();
    }
    
    //enemy
    public void play_ground_pound()
    {
        enemy_sfx.clip = ground_pound;
        enemy_sfx.Play();
    }
    
    public void play_potion()
    {
        enemy_sfx.clip = potion;
        enemy_sfx.Play();
    }
    
    public void play_enemy_damage()
    {
        enemy_sfx.clip = enemy_damage;
        enemy_sfx.Play();
    }

    public void play_enemy_die()
    {
        enemy_sfx.clip = enemy_die;
        enemy_sfx.Play();
    }
    
    public void play_sword()
    {
        enemy_sfx.clip = sword;
        enemy_sfx.Play();
    }
    
    //music
    public void play_level_music()
    {
        music.clip = level_music;
        music.Play();
    }

    public void play_end_music()
    {
        music.clip = end_music;
        music.Play();
    }

    public void play_win_music()
    {
        music.clip = win_music;
        music.Play();
    }

    public void stop_music()
    {
        music.Stop();
    }

    public void pause_music()
    {
        music.Pause();
    }

    public void unpause_music()
    {
        music.UnPause();
    }
}
