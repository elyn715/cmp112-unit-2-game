using System;
using NUnit.Framework;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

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
                Debug.Log("awake init");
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

    public GameObject title_start_button;
    public GameObject tutorial_start_button;
    public GameObject settings_start_button;
    public GameObject upgrade_start_button;
    public GameObject pause_start_button;
    public GameObject end_start_button;
    
    //on start, show title, deactivate all others, disable in game

    private void init()
    {
        title_buttons.instance.gameObject.SetActive(true);
        
        tutorial_buttons.instance.gameObject.SetActive(false);
        settings_buttons.instance.gameObject.SetActive(false);
        pause_buttons.instance.gameObject.SetActive(false);
        upgrades.instance.gameObject.SetActive(false);
        ending_buttons.instance.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(false);

        Debug.Log("selected set to title from init");
        if(use_controller) EventSystem.current.SetSelectedGameObject(title_start_button);

        can_pause = false;
        player.instance.input.enabled = false;
        
        Debug.Log("init called");
    }
    
    void Start()
    {
        Debug.Log("start init");
        init();
    }

    [SerializeField] private bool can_pause = false;

    void OnPause(InputValue value)
    {
        if (can_pause)
        {
            game_to_pause();
        }
    }

    public void title_to_tutorial()
    {
        title_buttons.instance.gameObject.SetActive(false);
        tutorial_buttons.instance.gameObject.SetActive(true);
        
        Debug.Log("selected set to tutorial from title to tutorial");
        if(use_controller) EventSystem.current.SetSelectedGameObject(tutorial_start_button);
    }

    public void title_to_game()
    {
        title_buttons.instance.gameObject.SetActive(false);
        //in_game_ui.instance.GetComponent<Canvas>().enabled = true;
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
        
        
        player.instance.gameObject.SetActive(true);

        //if no data has been saved, show the controls explanation screen
        Time.timeScale = 1;
        
        in_game_ui.instance.reset();
        
        camera.instance.play_level_music();


        player.instance.input.enabled = true;
        
        Debug.Log("selected set to null from title to game");
        if(use_controller) EventSystem.current.SetSelectedGameObject(null);
    }

    public void tutorial_to_game()
    {
        tutorial_buttons.instance.gameObject.SetActive(false);
        //in_game_ui.instance.GetComponent<Canvas>().enabled = true;
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
        
        
        player.instance.gameObject.SetActive(true);

        //if no data has been saved, show the controls explanation screen
        Time.timeScale = 1;
        
        in_game_ui.instance.reset();
        
        camera.instance.play_level_music();


        player.instance.input.enabled = true;
        
        
        Debug.Log("selected set to null from tutorial to game");
        if(use_controller) EventSystem.current.SetSelectedGameObject(null);
    }

    public void title_to_settings()
    {
        title_buttons.instance.gameObject.SetActive(false);
        settings_buttons.instance.gameObject.SetActive(true);
        
        
        Debug.Log("selected set to settings from title to settings");
        if(use_controller) EventSystem.current.SetSelectedGameObject(settings_start_button);
    }

    public void settings_to_title()
    {
        settings_buttons.instance.gameObject.SetActive(false);
        title_buttons.instance.gameObject.SetActive(true);
        
        Debug.Log("selected set to title from settings to title");
        if(use_controller) EventSystem.current.SetSelectedGameObject(title_start_button);

        //awake_init_pending = true;
        in_game_ui.instance.gameObject.SetActive(false);
        
        player.instance.reset();
        
        //reset spawner
        spawner.instance.reset();
        
        //next weather
        //camera.instance.GetComponentInChildren<weather_machine>().next_state();
        
        //upgrades.instance.next_run(true);
        player.instance.gameObject.SetActive(false);
        camera.instance.stop_music();
        
        
        
        
    }

    public void game_to_pause()
    {
        pause_buttons.instance.gameObject.SetActive(true);
        in_game_ui.instance.gameObject.SetActive(false);
        can_pause = false;
        
        Time.timeScale = 0;
        camera.instance.pause_music();


        player.instance.input.enabled = false;
        
        
        Debug.Log("selected set to pause from game to pause");
        if(use_controller) EventSystem.current.SetSelectedGameObject(pause_start_button);
    }

    public void pause_to_settings()
    {
        pause_buttons.instance.gameObject.SetActive(false);
        settings_buttons.instance.gameObject.SetActive(true);
        
        Debug.Log("selected set to settings from pause to settings");
        if(use_controller) EventSystem.current.SetSelectedGameObject(settings_start_button);
    }

    public void settings_to_pause()
    {
        settings_buttons.instance.gameObject.SetActive(false);
        pause_buttons.instance.gameObject.SetActive(true);
        
        Debug.Log("selected set to pause from settings to pause");
        if(use_controller) EventSystem.current.SetSelectedGameObject(pause_start_button);
    }

    public void pause_to_title()
    {
        //SceneManager.LoadScene(0);
        
        pause_buttons.instance.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(false);
        title_buttons.instance.gameObject.SetActive(true);
        
        
        //upgrades.instance.next_run(true);
        //player.instance.gameObject.SetActive(false);
        //camera.instance.stop_music();
        
        
        player.instance.reset();
        
        //reset spawner
        spawner.instance.reset();
        
        //next weather
        camera.instance.GetComponentInChildren<weather_machine>().next_state();
        
        //upgrades.instance.next_run(true);
        player.instance.gameObject.SetActive(false);
        camera.instance.stop_music();
        
        
        Debug.Log("selected set to start from pause to title");
        if(use_controller) EventSystem.current.SetSelectedGameObject(title_start_button);

        //awake_init_pending = true;
    }

    public void pause_to_game()
    {
        pause_buttons.instance.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;


        player.instance.input.enabled = true;
        
        
        Debug.Log("selected set to null from pause to game");
        if(use_controller) EventSystem.current.SetSelectedGameObject(null);
    }

    public void game_to_upgrades()
    {
        in_game_ui.instance.gameObject.SetActive(false);
        upgrades.instance.gameObject.SetActive(true);
        can_pause = false;


        player.instance.input.enabled = false;
        
        
        Debug.Log("selected set to upgrade from game to upgrade");
        if(use_controller) EventSystem.current.SetSelectedGameObject(upgrade_start_button);
        else EventSystem.current.SetSelectedGameObject(null);
    }

    public void upgrades_to_game()
    {
        upgrades.instance.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
        
        //next run stuff
        Time.timeScale = 1;
        in_game_ui.instance.saved_text_pending = true;
        camera.instance.play_level_music();
        save_data.instance.save_player_data();
        
        
        player.instance.reset();
        
        //reset spawner
        spawner.instance.reset();
        
        //next weather
        camera.instance.GetComponentInChildren<weather_machine>().next_state();



        player.instance.input.enabled = true;

        
        Debug.Log("selected set to null from upgrades to game");
        if(use_controller) EventSystem.current.SetSelectedGameObject(null);
    }

    public void game_to_end()
    {
        in_game_ui.instance.gameObject.SetActive(false);
        ending_buttons.instance.gameObject.SetActive(true);
        can_pause = false;


        player.instance.input.enabled = false;
        
        
        Debug.Log("selected set to end from game to end");
        if(use_controller) EventSystem.current.SetSelectedGameObject(end_start_button);
    }

    public void end_to_title()
    {
        ending_buttons.instance.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(false);
        title_buttons.instance.gameObject.SetActive(true);
        
        
        
        
        player.instance.reset();
        
        //reset spawner
        spawner.instance.reset();
        
        //next weather
        camera.instance.GetComponentInChildren<weather_machine>().next_state();
        
        //upgrades.instance.next_run(true);
        player.instance.gameObject.SetActive(false);
        camera.instance.stop_music();
        
        
        
        
        Debug.Log("selected set title from end to title");
        if(use_controller) EventSystem.current.SetSelectedGameObject(title_start_button);
    }
}
