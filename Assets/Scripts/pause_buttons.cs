using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class pause_buttons : MonoBehaviour
{
    public static pause_buttons instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void exit_to_title()
    {
        canvas_control.instance.pause_to_title();
        //reset stuff
        //show title
        //SceneManager.LoadScene(0);

        //reset and hide stuff
        upgrades.instance.next_run(true);
        player.instance.gameObject.SetActive(false);
        camera.instance.stop_music();

        
    }

    public void unpause()
    {
        Time.timeScale = 1;
        camera.instance.unpause_music();
        
        canvas_control.instance.pause_to_game();
    }
    
    //use the title screen version
    public void settings()
    {
        //show settings menu
        settings_buttons.instance.was_opened_by_title = false;
        canvas_control.instance.pause_to_settings();
    }
    
    
}
