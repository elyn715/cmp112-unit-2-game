using TMPro;
using UnityEngine;

public class ending_buttons : MonoBehaviour
{
    public static ending_buttons instance;
    
    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>())
        {
            if (text.name == "deaths_text") deaths_text = text;
            else if(text.name == "upgrades_text") upgrades_text = text;
            else if(text.name == "time_text") time_text = text;
        }
        
        GetComponent<Canvas>().enabled = false;
    }

    private TMP_Text deaths_text;
    private TMP_Text upgrades_text;
    private TMP_Text time_text;
    
    public void update_details()
    {
        //get deaths from save data
        //get upgrades from run end ui
        //get time from save data

        deaths_text.text = save_data.instance.get_deaths() + " deaths";
        upgrades_text.text = save_data.instance.get_upgrades_bought() + " upgrades purchased";
        time_text.text = "completed in " + in_game_ui.instance.get_time_survived(save_data.instance.get_time() + in_game_ui.instance.seconds_since_start);
    }
    
    //return button does the same as exit to title from pause
    public void return_button()
    {
        GetComponent<Canvas>().enabled = false;
        pause_buttons.instance.exit_to_title();
        camera.instance.stop_music();
    }
}
