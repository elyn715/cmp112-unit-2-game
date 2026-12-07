using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class end_of_run : MonoBehaviour
{
    public static end_of_run instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }
    
    private TMP_Text time_text;
    private TMP_Text money_text;
    private TMP_Text enemies_text;
    
    void Start()
    {
        //hide
        GetComponent<Canvas>().enabled = false;
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>())
        {
            if (text.name == "time_num_text") time_text = text;
            if(text.name == "money_num_text") money_text = text;
            if(text.name == "enemies_num_text") enemies_text = text;
        }
    }

    public void show_end_screen()
    {
        Time.timeScale = 0;

        in_game_ui.instance.GetComponent<Canvas>().enabled = false;
        GetComponent<Canvas>().enabled = true;
        
        time_text.text = player.instance.get_time_survived();
        money_text.text = player.instance.get_money().ToString();
        enemies_text.text = player.instance.enemies_defeated.ToString();
    }
    
    //restart button function
    public void next_run()
    {
        SceneManager.LoadScene(0);
        player.instance.reset_pending = true;
        in_game_ui.instance.GetComponent<Canvas>().enabled = true;
        GetComponent<Canvas>().enabled = false;
        Time.timeScale = 1;
    }
}
