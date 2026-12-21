using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class canvas_control : MonoBehaviour
{
    //in charge of canvas active states
    public static canvas_control instance;
    
    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            if (instance.awake_init_pending)
            {
                init();
                instance.awake_init_pending = false;
            }
            
            Destroy(gameObject);
        }

        if (Gamepad.all.Count > 0)
        {
            Debug.Log("controller found");
            use_controller = true;
        }
    }
    
    [NonSerialized] public bool awake_init_pending = false;
    [NonSerialized] public bool use_controller = false;
    
    //on start, show title, deactivate all others, disable in game

    private void init()
    {
        title_buttons.instance.gameObject.SetActive(true);
        
        tutorial_buttons.instance.gameObject.SetActive(false);
        settings_buttons.instance.gameObject.SetActive(false);
        pause_buttons.instance.gameObject.SetActive(false);
        upgrades.instance.gameObject.SetActive(false);
        ending_buttons.instance.gameObject.SetActive(false);
        
        //in_game_ui.instance.GetComponent<Canvas>().enabled = false;
        in_game_ui.instance.gameObject.SetActive(false);
    }
    
    void Start()
    {
        init();
    }

    [SerializeField] private bool can_pause = false;
    
    void OnPause(InputValue value)
    {
        if (can_pause)
        {
            Time.timeScale = 0;
            camera.instance.pause_music();
            game_to_pause();
        }
    }

    public void title_to_tutorial()
    {
        title_buttons.instance.gameObject.SetActive(false);
        tutorial_buttons.instance.gameObject.SetActive(true);
    }

    public void title_to_game()
    {
        title_buttons.instance.gameObject.SetActive(false);
        //in_game_ui.instance.GetComponent<Canvas>().enabled = true;
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
    }

    public void tutorial_to_game()
    {
        tutorial_buttons.instance.gameObject.SetActive(false);
        //in_game_ui.instance.GetComponent<Canvas>().enabled = true;
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
    }

    public void title_to_settings()
    {
        title_buttons.instance.gameObject.SetActive(false);
        settings_buttons.instance.gameObject.SetActive(true);
    }

    public void settings_to_title()
    {
        settings_buttons.instance.gameObject.SetActive(false);
        title_buttons.instance.gameObject.SetActive(true);
    }

    public void game_to_pause()
    {
        pause_buttons.instance.gameObject.SetActive(true);
        //in_game_ui.instance.GetComponent<Canvas>().enabled = false;
        in_game_ui.instance.gameObject.SetActive(false);
        can_pause = false;
    }

    public void pause_to_settings()
    {
        pause_buttons.instance.gameObject.SetActive(false);
        settings_buttons.instance.gameObject.SetActive(true);
    }

    public void settings_to_pause()
    {
        settings_buttons.instance.gameObject.SetActive(false);
        pause_buttons.instance.gameObject.SetActive(true);
    }

    public void pause_to_title()
    {
        pause_buttons.instance.gameObject.SetActive(false);
        //in_game_ui.instance.GetComponent<Canvas>().enabled = false;
        in_game_ui.instance.gameObject.SetActive(false);
        title_buttons.instance.gameObject.SetActive(true);
    }

    public void pause_to_game()
    {
        pause_buttons.instance.gameObject.SetActive(false);
        //in_game_ui.instance.GetComponent<Canvas>().enabled = true;
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
    }

    public void game_to_upgrades()
    {
        //in_game_ui.instance.GetComponent<Canvas>().enabled = false;
        in_game_ui.instance.gameObject.SetActive(false);
        upgrades.instance.gameObject.SetActive(true);
        can_pause = false;
    }

    public void upgrades_to_game()
    {
        upgrades.instance.gameObject.SetActive(false);
        //in_game_ui.instance.GetComponent<Canvas>().enabled = true;
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
    }

    public void game_to_end()
    {
        //in_game_ui.instance.GetComponent<Canvas>().enabled = false;
        in_game_ui.instance.gameObject.SetActive(false);
        ending_buttons.instance.gameObject.SetActive(true);
        can_pause = false;
    }

    public void end_to_title()
    {
        ending_buttons.instance.gameObject.SetActive(false);
        //in_game_ui.instance.GetComponent<Canvas>().enabled = false;
        in_game_ui.instance.gameObject.SetActive(false);
        title_buttons.instance.gameObject.SetActive(true);
    }
}
