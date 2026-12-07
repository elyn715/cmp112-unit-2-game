using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class upgrades : MonoBehaviour
{
    public static upgrades instance;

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

    //health up stuff - increases by 50 each time
    public int health_up_price = 100;
    public int total_health_upgrades = 5;
    
    //attack up stuff - increases by 1 each time
    public int attack_up_price = 200;
    public int total_attack_upgrades = 5;
    
    //1 time
    public int sprint_price = 500;
    public int null_knockback_price = 500;
    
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
        
        //set button values
        foreach (Button button in GetComponentsInChildren<Button>())
        {
            if (button.gameObject.CompareTag("health_up"))
            {
                button.GetComponentInChildren<TMP_Text>().text = health_up_price.ToString() + " money";
            }
            else if (button.gameObject.CompareTag("attack_up"))
            {
                button.GetComponentInChildren<TMP_Text>().text = attack_up_price.ToString() + " money";
            }
            else if (button.gameObject.CompareTag("sprint"))
            {
                button.GetComponentInChildren<TMP_Text>().text = sprint_price.ToString() + " money";
            }
            else if (button.gameObject.CompareTag("null_knockback"))
            {
                button.GetComponentInChildren<TMP_Text>().text = null_knockback_price.ToString() + " money";
            }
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

    //prices will double after purchase if there are further upgrades
    public void health_up_button()
    {
        
    }

    public void attack_up_button()
    {
        
    }

    public void sprint_button()
    {
        
    }

    public void null_knockback_button()
    {
        
    }
}
