using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    }

    //text fields
    [SerializeField] private TMP_Text deaths_text;
    [SerializeField] private TMP_Text upgrades_text;
    [SerializeField] private TMP_Text time_text;
    
    public void update_details()
    {
        //update text to current data
        deaths_text.text = save_data.instance.get_deaths() + " deaths";
        upgrades_text.text = save_data.instance.get_upgrades_bought() + " upgrades purchased";
        time_text.text = "completed in " + in_game_ui.instance.get_time_survived(save_data.instance.get_time() + in_game_ui.instance.seconds_since_start);
    }
}
