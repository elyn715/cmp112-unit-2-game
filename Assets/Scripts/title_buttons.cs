using System;
using UnityEngine;

public class title_buttons : MonoBehaviour
{
    public static title_buttons instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            //already exists, copy values over
            if (!instance.ignore_reload)
            {
                //hide player, in game ui, pause screen
                Time.timeScale = 0;
                
                player.instance.gameObject.SetActive(false);
            }
            else
            {
                instance.ignore_reload = false;
            }
            
            Destroy(gameObject);
        }
    }

    public bool ignore_reload = false;
    
    void Start()
    {
        //hide player, in game ui, pause screen
        Time.timeScale = 0;
        player.instance.gameObject.SetActive(false);
    }

    public void start_button()
    {
        if (!save_data.instance.get_data_saved_state())
        {
            //show tutorial
            canvas_control.instance.title_to_tutorial();
        }
        else
        {
            //go straight to game
            canvas_control.instance.title_to_game();
            //start_game();
        }
    }
    
    public void start_game()
    {
        //pass control to player, hide self
        player.instance.gameObject.SetActive(true);

        //if no data has been saved, show the controls explanation screen
        Time.timeScale = 1;
        
        in_game_ui.instance.reset();
        
        camera.instance.play_level_music();
    }

    public void exit()
    {
        //save data here
        Application.Quit();
    }

    public void settings()
    {
        //show settings menu
        settings_buttons.instance.was_opened_by_title = true;
        canvas_control.instance.title_to_settings();
    }
}