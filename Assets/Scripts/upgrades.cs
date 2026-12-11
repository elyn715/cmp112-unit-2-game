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

    private Button health_button;
    private Button attack_button;
    //hold control to sprint
    private Button sprint_button;
    private Button null_knockback_button;
    private Button double_jump_button;
    private Button more_potions_button;
    //press c to dodge
    private Button dodge_button;
    //hold down attack for 2 seconds then release
    private Button sword_spin_button;
    //press down in midair
    private Button ground_pound_button;
    
    //health up stuff - increases by 50 each time
    public int health_up_price = 100;
    public int total_health_upgrades = 5;
    private int health_upgrades_used = 0;
    
    //attack up stuff - increases by 1 each time
    public int attack_up_price = 200;
    public int total_attack_upgrades = 5;
    private int attack_upgrades_used = 0;
    
    //up to 3 potions - does not increase
    public int potion_up_price = 1000;
    public int total_potion_upgrades = 2;
    private int potion_upgrades_used = 0;
    
    //1 time
    public int sprint_price = 500;
    public int null_knockback_price = 500;
    public int double_jump_price = 300;
    public int dodge_price = 600;
    public int sword_spin_price = 3000;
    public int ground_pound_price = 2000;
    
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
                health_button = button;
            }
            else if (button.gameObject.CompareTag("attack_up"))
            {
                button.GetComponentInChildren<TMP_Text>().text = attack_up_price.ToString() + " money";
                attack_button = button;
            }
            else if (button.gameObject.CompareTag("sprint"))
            {
                button.GetComponentInChildren<TMP_Text>().text = sprint_price.ToString() + " money";
                sprint_button = button;
            }
            else if (button.gameObject.CompareTag("null_knockback"))
            {
                button.GetComponentInChildren<TMP_Text>().text = null_knockback_price.ToString() + " money";
                null_knockback_button = button;
            }
            else if (button.gameObject.CompareTag("double_jump"))
            {
                button.GetComponentInChildren<TMP_Text>().text = double_jump_price.ToString() + " money";
                double_jump_button = button;
            }
            else if (button.gameObject.CompareTag("more_potions"))
            {
                button.GetComponentInChildren<TMP_Text>().text = potion_up_price.ToString() + " money";
                more_potions_button = button;
            }
            else if (button.gameObject.CompareTag("dodge"))
            {
                button.GetComponentInChildren<TMP_Text>().text = dodge_price.ToString() + " money";
                dodge_button = button;
            }
            else if (button.gameObject.CompareTag("sword_spin"))
            {
                button.GetComponentInChildren<TMP_Text>().text = sword_spin_price.ToString() + " money";
                sword_spin_button = button;
            }
            else if (button.gameObject.CompareTag("ground_pound"))
            {
                button.GetComponentInChildren<TMP_Text>().text = ground_pound_price.ToString() + " money";
                ground_pound_button = button;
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
    public void buy_health()
    {
        //use the button
        //if max reached, hide button
        if (player.instance.get_money() >= health_up_price)
        {
            //increase player health
            player.instance.max_health += 50;
            ++health_upgrades_used;
            
            player.instance.subtract_money(health_up_price);
            money_text.text = player.instance.get_money().ToString();

            if (health_upgrades_used >= total_health_upgrades)
            {
                //hide button
                health_button.gameObject.SetActive(false);
            }
            else
            {
                health_up_price *= 2;
                health_button.GetComponentInChildren<TMP_Text>().text = health_up_price.ToString() + " money";
            }
        }
    }

    public void buy_attack()
    {
        if (player.instance.get_money() >= attack_up_price)
        {
            //increase attack
            ++player.instance.attack;
            ++attack_upgrades_used;
            
            player.instance.subtract_money(attack_up_price);
            money_text.text = player.instance.get_money().ToString();

            if (attack_upgrades_used >= total_attack_upgrades)
            {
                attack_button.gameObject.SetActive(false);
            }
            else
            {
                attack_up_price *= 2;
                attack_button.GetComponentInChildren<TMP_Text>().text = attack_up_price.ToString() + " money";
            }
        }
    }

    public void buy_sprint()
    {
        if (player.instance.get_money() >= sprint_price)
        {
            //sprint
            player.instance.can_sprint = true;
            
            player.instance.subtract_money(sprint_price);
            money_text.text = player.instance.get_money().ToString();
            
            sprint_button.gameObject.SetActive(false);
        }
    }

    public void buy_null_knockback()
    {
        if (player.instance.get_money() >= null_knockback_price)
        {
            //sprint
            player.instance.knockback_immune = true;
            
            player.instance.subtract_money(null_knockback_price);
            money_text.text = player.instance.get_money().ToString();
            
            null_knockback_button.gameObject.SetActive(false);
        }
    }

    public void buy_double_jump()
    {
        if (player.instance.get_money() >= double_jump_price)
        {
            //double jump
            player.instance.can_double_jump = true;
            
            player.instance.subtract_money(double_jump_price);
            money_text.text = player.instance.get_money().ToString();
            
            double_jump_button.gameObject.SetActive(false);
        }
    }

    public void buy_potion()
    {
        if (player.instance.get_money() >= potion_up_price)
        {
            //increase attack
            ++player.instance.max_potions;
            ++potion_upgrades_used;
            
            player.instance.subtract_money(potion_up_price);
            money_text.text = player.instance.get_money().ToString();

            if (potion_upgrades_used >= total_potion_upgrades)
            {
                more_potions_button.gameObject.SetActive(false);
            }
        }
    }

    public void buy_dodge()
    {
        if (player.instance.get_money() >= dodge_price)
        {
            //double jump
            player.instance.can_dodge = true;
            
            player.instance.subtract_money(dodge_price);
            money_text.text = player.instance.get_money().ToString();
            
            dodge_button.gameObject.SetActive(false);
        }
    }

    public void buy_sword_spin()
    {
        if (player.instance.get_money() >= sword_spin_price)
        {
            //double jump
            player.instance.sword.can_sword_spin = true;
            
            player.instance.subtract_money(sword_spin_price);
            money_text.text = player.instance.get_money().ToString();
            
            sword_spin_button.gameObject.SetActive(false);
        }
    }

    public void buy_ground_pound()
    {
        if (player.instance.get_money() >= ground_pound_price)
        {
            //double jump
            player.instance.can_ground_pound = true;
            
            player.instance.subtract_money(ground_pound_price);
            money_text.text = player.instance.get_money().ToString();
            
            ground_pound_button.gameObject.SetActive(false);
        }
    }
}
