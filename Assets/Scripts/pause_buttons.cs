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
    
    void Start()
    {
        GetComponent<Canvas>().enabled = false;
    }
    
    public void exit_to_title()
    {
        //reset stuff
        //show title
        //title_buttons.instance.get_canvas("title").enabled = true;
        SceneManager.LoadScene(0);
        
        //reset and hide stuff
        upgrades.instance.next_run(true);
        player.instance.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(false);
        
        //hide pause
        //title_buttons.instance.get_canvas("pause").enabled = false;
        GetComponent<Canvas>().enabled = false;

        //Time.timeScale = 0;
    }
    
    public void unpause()
    {
        Time.timeScale = 1;
        GetComponent<Canvas>().enabled = false;
    }
    
    //use the title screen version
    public void settings()
    {
        //show settings menu
        Debug.Log("settings pressed");
        settings_buttons.instance.was_opened_by_title = false;
        settings_buttons.instance.GetComponent<Canvas>().enabled = true;
        GetComponent<Canvas>().enabled = false;
    }
    
    void OnPause(InputValue value)
    {
        if (!upgrades.instance.GetComponent<Canvas>().enabled && !title_buttons.instance.GetComponent<Canvas>().enabled)
        {
            Time.timeScale = 0;
            GetComponent<Canvas>().enabled = true;
        }
    }
}
