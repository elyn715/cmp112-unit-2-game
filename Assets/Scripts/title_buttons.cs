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
        else Destroy(gameObject);
    }

    void Start()
    {
        //load data
        save_data.instance.load_player_data();
    }
    
    public void start_button()
    {
        //no data, show tutorial
        if (!save_data.instance.get_data_saved_state()) canvas_control.instance.title_to_tutorial();
        //go straight to game
        else canvas_control.instance.title_to_game();
    }

    public void exit()
    {
        //end game
        Application.Quit();
    }

    public void settings()
    {
        //set previous state and move screen
        settings_buttons.instance.was_opened_by_title = true;
        canvas_control.instance.title_to_settings();
    }
}