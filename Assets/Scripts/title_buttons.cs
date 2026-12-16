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

    public bool ignore_reload = false;
    
    void Start()
    {
        if (!ignore_reload)
        {
            //hide player, in game ui, pause screen
            Time.timeScale = 0;
            
            player.instance.gameObject.SetActive(false);
            in_game_ui.instance.gameObject.SetActive(false);
        }
        else
        {
            ignore_reload = false;
        }
    }
    
    public void start_game()
    {
        //pass control to player, hide self
        player.instance.gameObject.SetActive(true);
        in_game_ui.instance.gameObject.SetActive(true);
        get_canvas("title").enabled = false;

        Time.timeScale = 1;
    }

    public void exit()
    {
        //save data here
        Application.Quit();
    }

    public void settings()
    {
        //show settings menu
        Debug.Log("settings pressed");
    }
}
