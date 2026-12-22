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
        
        //load volume
        volume_slider.value = save_data.instance.get_volume();
        
        //hide reset prompt
        reset_prompt.SetActive(false);
    }
    
    //will return to the title in this state
    [NonSerialized] public bool was_opened_by_title = true;
    
    //fields
    public Slider volume_slider;
    public GameObject reset_prompt;
    [SerializeField] private Button reset_button;
    [SerializeField] private Button return_button;
    [SerializeField] private Button yes_button;
    [SerializeField] private Button no_button;
    
    //function for settings reset button
    public void reset_data()
    {
        //show prompt
        reset_prompt.gameObject.SetActive(true);

        //disable other options
        volume_slider.interactable = false;
        reset_button.interactable = false;
        return_button.interactable = false;
        
        //set selected for controller
        if(canvas_control.instance.use_controller) EventSystem.current.SetSelectedGameObject(yes_button.gameObject);
    }

    //no button
    public void no()
    {
        //hide prompt
        reset_prompt.gameObject.SetActive(false);
        
        //enable other options
        volume_slider.interactable = true;
        reset_button.interactable = true;
        return_button.interactable = true;
        
        //set selected for controller
        if(canvas_control.instance.use_controller) EventSystem.current.SetSelectedGameObject(reset_button.gameObject);
    }
    
    //return button
    public void return_from_settings()
    {
        //return to the canvas that opened this one
        if (was_opened_by_title) canvas_control.instance.settings_to_title(); //to title
        else canvas_control.instance.settings_to_pause(); //to pause
    }

    //volume slider
    public void change_volume()
    {
        //change all audio sources
        foreach (AudioSource audio in camera.instance.GetComponentsInChildren<AudioSource>())
        {
            audio.volume = volume_slider.value;
        }
    }

    public void yes()
    {
        //hide prompt
        reset_prompt.SetActive(false);

        //enable other options
        volume_slider.interactable = true;
        reset_button.interactable = true;
        return_button.interactable = true;
        
        //reset data
        save_data.instance.reset_player_data();
        if (!was_opened_by_title) canvas_control.instance.settings_to_title(); //to title
        else
        {
            //was already from title, game not started
            //reset player, set selected
            player.instance.reset();
            if(canvas_control.instance.use_controller) EventSystem.current.SetSelectedGameObject(reset_button.gameObject);
        }
    }
}
