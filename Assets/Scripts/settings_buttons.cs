using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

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
        
        volume_slider = GetComponentInChildren<Slider>();
        volume_slider.value = save_data.instance.get_volume();
        
        //get buttons
        foreach (Button button in GetComponentsInChildren<Button>())
        {
            if(button.name == "reset_button") reset_button = button;
            else if(button.name == "return_button") return_button = button;
            else if(button.name == "yes_button") yes_button = button;
            else if (button.name == "no_button") no_button = button;
        }
        
        reset_prompt.SetActive(false);
    }
    
    //will return to the title in this state
    [NonSerialized] public bool was_opened_by_title = true;
    
    [NonSerialized] public Slider volume_slider;
    public GameObject reset_prompt;

    //buttons
    private Button reset_button;
    private Button return_button;
    private Button yes_button;
    private Button no_button;
    
    public void reset_data()
    {
        //deactivate other buttons
        //set no to active
        reset_prompt.gameObject.SetActive(true);

        volume_slider.interactable = false;
        reset_button.interactable = false;
        return_button.interactable = false;
        
        EventSystem.current.SetSelectedGameObject(yes_button.gameObject);
    }

    public void no()
    {
        //set active to reset data
        //activate all
        reset_prompt.gameObject.SetActive(false);
        
        volume_slider.interactable = true;
        reset_button.interactable = true;
        return_button.interactable = true;
        
        EventSystem.current.SetSelectedGameObject(reset_button.gameObject);
    }
    
    public void return_from_settings()
    {
        //return to the canvas that opened this one
        if (was_opened_by_title)
        {
            //show title
            canvas_control.instance.settings_to_title();
        }
        else canvas_control.instance.settings_to_pause();
    }

    public void change_volume()
    {
        Debug.Log("in change volume");
        foreach (AudioSource audio in camera.instance.GetComponentsInChildren<AudioSource>())
        {
            Debug.Log(audio.name);
            audio.volume = volume_slider.value;
        }
        //Debug.Log("volume is now " + volume_slider.value);
    }

    public void yes()
    {
        //call reset function
        //if on settings, return to title
        reset_prompt.SetActive(false);

        volume_slider.interactable = true;
        reset_button.interactable = true;
        return_button.interactable = true;
        
        
        
        save_data.instance.reset_player_data();
        if (!was_opened_by_title)
        {
            Debug.Log("returning to title");
            /*SceneManager.LoadScene(0);

            //reset and hide stuff
            upgrades.instance.next_run(true);
            player.instance.gameObject.SetActive(false);
            camera.instance.stop_music();*/

            //reset and title
            
            
            canvas_control.instance.settings_to_title();
        }
        else
        {
            //reset
            player.instance.reset();
            EventSystem.current.SetSelectedGameObject(reset_button.gameObject);
        }
    }
}
