using System;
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
        
        GetComponent<Canvas>().enabled = false;
        volume_slider = GetComponentInChildren<Slider>();
        volume_slider.value = save_data.instance.get_volume();
    }
    
    //will return to the title in this state
    [NonSerialized] public bool was_opened_by_title = true;
    
    private Slider volume_slider;
    
    public void reset_data()
    {
        Debug.Log("reset data stuff");
    }

    public void return_button()
    {
        //return to the canvas that opened this one
        if (was_opened_by_title)
        {
            //show title
            title_buttons.instance.GetComponent<Canvas>().enabled = true;
        }
        else pause_buttons.instance.GetComponent<Canvas>().enabled = true;

        //hide self
        GetComponent<Canvas>().enabled = false;
    }

    public void change_volume()
    {
        camera.instance.GetComponent<AudioSource>().volume = volume_slider.value;
        Debug.Log("volume is now " + volume_slider.value);
    }
}
