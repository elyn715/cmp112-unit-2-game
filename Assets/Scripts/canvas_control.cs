using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class canvas_control : MonoBehaviour
{
    //in charge of moving between screens
    public static canvas_control instance;
    
    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        //check for controllers
        if (Gamepad.all.Count > 0) use_controller = true;
    }
    
    //use controller if one is connected
    [NonSerialized] public bool use_controller = false;

    //first activated button for each screen
    public GameObject title_start_button;
    public GameObject tutorial_start_button;
    public GameObject settings_start_button;
    public GameObject upgrade_start_button;
    public GameObject pause_start_button;
    public GameObject end_start_button;
    
    //canvases
    public Canvas pause_screen;
    public Canvas tutorial_screen;
    
    //pause
    private bool can_pause = false;
    
    void Start()
    {
        //deactivate all canvases other than title
        tutorial_screen.gameObject.SetActive(false);
        settings_buttons.instance.gameObject.SetActive(false);
        pause_screen.gameObject.SetActive(false);
        upgrades.instance.gameObject.SetActive(false);
        ending_buttons.instance.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(false);

        //set selected for controller
        if(use_controller) EventSystem.current.SetSelectedGameObject(title_start_button);
        
        //disable pause and player input
        can_pause = false;
        player.instance.input.enabled = false;
        player.instance.gameObject.SetActive(false);
        Time.timeScale = 0;
    }

    //pause
    void OnPause(InputValue value)
    {
        if (can_pause) game_to_pause();
    }

    //level management
    private void to_level()
    {
        //enable player
        player.instance.gameObject.SetActive(true);
        player.instance.input.enabled = true;
        
        //reset ui and start music
        in_game_ui.instance.reset();
        camera.instance.play_level_music();
        
        //move game
        Time.timeScale = 1;
    }

    private void reset_level()
    {
        //reset player
        player.instance.reset();
        player.instance.gameObject.SetActive(false);
        
        //reset ui
        in_game_ui.instance.reset();
        
        //reset spawner
        spawner.instance.reset();
        
        //next weather and music
        camera.instance.GetComponentInChildren<weather_machine>().next_state();
        camera.instance.stop_music();
    }
    
    //screen transitions
    public void title_to_tutorial()
    {
        //hide title, show tutorial, set selected
        title_buttons.instance.gameObject.SetActive(false);
        tutorial_screen.gameObject.SetActive(true);
        if(use_controller) EventSystem.current.SetSelectedGameObject(tutorial_start_button);
    }

    public void title_to_game()
    {
        //hide title, show game, enable pausing, set selected
        title_buttons.instance.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
        if(use_controller) EventSystem.current.SetSelectedGameObject(null);
        
        //start level
        to_level();
    }

    public void tutorial_to_game()
    {
        //hide tutorial, show game, enable pausing, set selected
        tutorial_screen.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
        if(use_controller) EventSystem.current.SetSelectedGameObject(null);
        
        //start level
        to_level();
    }

    public void title_to_settings()
    {
        //hide title, show settings, set selected
        title_buttons.instance.gameObject.SetActive(false);
        settings_buttons.instance.gameObject.SetActive(true);
        if(use_controller) EventSystem.current.SetSelectedGameObject(settings_start_button);
    }

    public void settings_to_title()
    {
        //hide settings, show title, set selected
        settings_buttons.instance.gameObject.SetActive(false);
        title_buttons.instance.gameObject.SetActive(true);
        if(use_controller) EventSystem.current.SetSelectedGameObject(title_start_button);

        
        //reset player
        player.instance.reset();
        player.instance.gameObject.SetActive(false);
        
        //reset ui
        in_game_ui.instance.reset();
        
        //reset spawner
        spawner.instance.reset();
        
        //stop music
        camera.instance.stop_music();
    }

    public void game_to_pause()
    {
        //show pause, hide game, disable pausing, set selected
        pause_screen.gameObject.SetActive(true);
        in_game_ui.instance.gameObject.SetActive(false);
        can_pause = false;
        if(use_controller) EventSystem.current.SetSelectedGameObject(pause_start_button);
        else EventSystem.current.SetSelectedGameObject(null);
        
        //disable player input and music
        player.instance.input.enabled = false;
        camera.instance.pause_music();
        
        //stop game
        Time.timeScale = 0;
    }

    public void pause_to_settings()
    {
        //hide pause, show settings, set selected
        pause_screen.gameObject.SetActive(false);
        settings_buttons.instance.gameObject.SetActive(true);
        if(use_controller) EventSystem.current.SetSelectedGameObject(settings_start_button);
        
        //set previous screen
        settings_buttons.instance.was_opened_by_title = false;
    }

    public void settings_to_pause()
    {
        //hide settings, show pause, set selected
        settings_buttons.instance.gameObject.SetActive(false);
        pause_screen.gameObject.SetActive(true);
        if(use_controller) EventSystem.current.SetSelectedGameObject(pause_start_button);
        else EventSystem.current.SetSelectedGameObject(null);
    }

    public void pause_to_title()
    {
        //hide pause, show title, set selected
        pause_screen.gameObject.SetActive(false);
        title_buttons.instance.gameObject.SetActive(true);
        if(use_controller) EventSystem.current.SetSelectedGameObject(title_start_button);
        
        //level reset
        reset_level();
    }

    public void pause_to_game()
    {
        //hide pause, show game, enable pausing, set selected
        pause_screen.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
        if(use_controller) EventSystem.current.SetSelectedGameObject(null);

        //enable player input
        player.instance.input.enabled = true;
        
        //play music
        camera.instance.unpause_music();
        
        //move level
        Time.timeScale = 1;
    }

    public void game_to_upgrades()
    {
        //hide game, show upgrades, disable pausing, set selected
        in_game_ui.instance.gameObject.SetActive(false);
        upgrades.instance.gameObject.SetActive(true);
        can_pause = false;
        if(use_controller) EventSystem.current.SetSelectedGameObject(upgrade_start_button);
        else EventSystem.current.SetSelectedGameObject(null);

        //disable player input
        player.instance.input.enabled = false;
        
        //play music
        camera.instance.play_end_music();
        
        //stop level
        Time.timeScale = 0;
    }

    public void upgrades_to_game()
    {
        //hide upgrades, show game, enable pausing, set selected
        upgrades.instance.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(true);
        can_pause = true;
        if(use_controller) EventSystem.current.SetSelectedGameObject(null);
        
        
        //reset player
        player.instance.reset();
        player.instance.input.enabled = true;
        
        //reset ui
        in_game_ui.instance.reset();
        
        //reset spawner
        spawner.instance.reset();
        
        //save data
        save_data.instance.save_player_data();
        
        //next weather and music
        camera.instance.play_level_music();
        camera.instance.GetComponentInChildren<weather_machine>().next_state();
        
        //move game
        Time.timeScale = 1;
    }

    public void game_to_end()
    {
        //hide game, show end, disable pausing, set selected
        in_game_ui.instance.gameObject.SetActive(false);
        ending_buttons.instance.gameObject.SetActive(true);
        can_pause = false;
        if(use_controller) EventSystem.current.SetSelectedGameObject(end_start_button);
        
        //disable player input
        player.instance.input.enabled = false;
        
        //save data
        save_data.instance.save_player_data();
        
        //play music
        camera.instance.play_win_music();
        
        //update end screen
        ending_buttons.instance.update_details();
        
        //stop level
        Time.timeScale = 0;
    }

    public void end_to_title()
    {
        //hide end, show title, set selected
        ending_buttons.instance.gameObject.SetActive(false);
        title_buttons.instance.gameObject.SetActive(true);
        if(use_controller) EventSystem.current.SetSelectedGameObject(title_start_button);
        
        //level reset
        reset_level();
    }
}
