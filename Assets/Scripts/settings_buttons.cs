using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class settings_buttons : MonoBehaviour
{
    public static settings_buttons instance;
    
    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
        
        //GetComponent<Canvas>().enabled = false;
        volume_slider = GetComponentInChildren<Slider>();
        volume_slider.value = save_data.instance.get_volume();
        //Debug.Log("volume slider set to " + volume_slider.value);

        reset_prompt.SetActive(false);
    }
    
    //will return to the title in this state
    [NonSerialized] public bool was_opened_by_title = true;
    
    [NonSerialized] public Slider volume_slider;
    public GameObject reset_prompt;

    public void return_button()
    {
        //return to the canvas that opened this one
        if (was_opened_by_title)
        {
            //show title
            //title_buttons.instance.GetComponent<Canvas>().enabled = true;
            canvas_control.instance.settings_to_title();
        }
        else canvas_control.instance.settings_to_pause();
        //else pause_buttons.instance.GetComponent<Canvas>().enabled = true;

        //hide self
        //GetComponent<Canvas>().enabled = false;
        
        
    }

    public void change_volume()
    {
        Debug.Log("in change volume");
        foreach (AudioSource audio in camera.instance.GetComponentsInChildren<AudioSource>())
        {
            Debug.Log(audio.name);
            audio.volume = volume_slider.value;
        }
        //camera.instance.GetComponent<AudioSource>().volume = volume_slider.value;
        //Debug.Log("volume is now " + volume_slider.value);
    }

    public void reset_player_data()
    {
        //call reset function
        //if on settings, return to title
        save_data.instance.reset_player_data();
        if (!was_opened_by_title)
        {
            Debug.Log("returning to title");
            //GetComponent<Canvas>().enabled = false;
            pause_buttons.instance.exit_to_title();
        }
    }
}
