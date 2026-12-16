using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class pause_buttons : MonoBehaviour
{
    Canvas get_canvas(String tag)
    {
        foreach (Canvas c in FindObjectsByType<Canvas>())
        {
            if (c.gameObject.CompareTag(tag))
            {
                return c;
            }
        }
        return null;
    }
    
    void Start()
    {
        GetComponent<Canvas>().enabled = false;
    }
    
    public void exit_to_title()
    {
        //reset stuff
        get_canvas("title").enabled = true;
        player.instance.gameObject.SetActive(false);
        in_game_ui.instance.gameObject.SetActive(false);
        get_canvas("pause").enabled = false;
        Time.timeScale = 0;
    }
    
    public void unpause()
    {
        Time.timeScale = 1;
        get_canvas("pause").enabled = false;
    }
    
    public void settings()
    {
        //show settings menu
        Debug.Log("settings pressed");
    }
    
    void OnPause(InputValue value)
    {
        if (!upgrades.instance.GetComponent<Canvas>().enabled && !title_buttons.instance.GetComponent<Canvas>().enabled)
        {
            Time.timeScale = 0;
            get_canvas("pause").enabled = true;
        }
    }
}
