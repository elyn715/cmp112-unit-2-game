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
        
        //calculate world width and save z
        world_width = GetComponent<Camera>().orthographicSize * GetComponent<Camera>().aspect;

        //load music to remove delay when first playing
        level_music.LoadAudioData();
        end_music.LoadAudioData();
        win_music.LoadAudioData();
    }

    //stage bounds
    public float x_left_limit = -10.0f;
    public float x_right_limit = 20.0f;
    //player bounds
    public float y_player_upper_limit = 5.0f;
    public float y_player_lower_limit = -1.0f;
    
    //width for calculations that require world coordinates
    [NonSerialized] public float world_width;
    
    //ground pound shake
    public float shake_displacement = 0.2f;
    public float shake_speed = 5.0f;
    [NonSerialized] public bool is_shaking = false;
    private Vector3 shake_start_pos;
    private bool moving_left = true;
    private bool moving_right = false;
    
    //audio
    [SerializeField] private AudioSource music;
    [SerializeField] private AudioSource player_sfx;
    [SerializeField] private AudioSource enemy_sfx;
    [SerializeField] private AudioSource sword_sfx;
    [SerializeField] private AudioSource item_sfx;
    [SerializeField] private AudioSource ground_sfx;
    //sound effects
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
    //music
    public AudioClip level_music;
    public AudioClip end_music;
    public AudioClip win_music;

    void Update()
    {
        //manage shake movement
        if (is_shaking)
        {
            //moves left by displacement, then right by displacement * 2, then back to start
            if (moving_left)
            {
                //go left
                transform.position -= new Vector3(shake_speed * Time.deltaTime, 0, 0);

                if (transform.position.x <= shake_start_pos.x - shake_displacement)
                {
                    //displacement reached, go right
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
                    //dislpacement reached, go back to start
                    moving_right = false;
                }
            }
            else
            {
                //go back and end
                transform.position -= new Vector3(shake_speed * Time.deltaTime, 0, 0);

                if (transform.position.x <= shake_start_pos.x)
                {
                    //passed start, reset position
                    transform.position = shake_start_pos;
                    is_shaking = false;
                    moving_left = true;
                }
            }
        }
        else
        {
            //normal movement - follow player
            //set to player x
            transform.position = new Vector3(player.instance.transform.position.x, 0, transform.position.z);
        
            //screen bounds check
            if(transform.position.x - world_width < x_left_limit) transform.position = new Vector3(x_left_limit + world_width, transform.position.y, transform.position.z);
            else if(transform.position.x + world_width > x_right_limit) transform.position = new Vector3(x_right_limit - world_width, transform.position.y, transform.position.z);
            
            //player y bounds check
            if (player.instance.transform.position.y >= y_player_upper_limit) transform.position = new Vector3(transform.position.x, player.instance.transform.position.y - y_player_upper_limit, transform.position.z);
            else if(player.instance.transform.position.y <= y_player_lower_limit) transform.position = new Vector3(transform.position.x, player.instance.transform.position.y - y_player_lower_limit, transform.position.z);
        }
    }

    //start shaking - save current position
    public void shake_event()
    {
        is_shaking = true;
        shake_start_pos = transform.position;
    }
    
    //audio
    //player sound effects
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
    
    //enemy sound effects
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
    
    //sword sound effects
    public void play_sword()
    {
        enemy_sfx.clip = sword;
        enemy_sfx.Play();
    }
    public void play_sword_spin()
    {
        player_sfx.clip = sword_spin;
        player_sfx.Play();
    }
    
    //item sound effects
    public void play_money()
    {
        player_sfx.clip = money;
        player_sfx.Play();
    }
    public void play_potion()
    {
        enemy_sfx.clip = potion;
        enemy_sfx.Play();
    }
    
    //ground sound effects
    public void play_teleport()
    {
        player_sfx.clip = teleport;
        player_sfx.Play();
    }
    public void play_ground_pound()
    {
        enemy_sfx.clip = ground_pound;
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
