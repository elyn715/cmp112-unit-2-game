using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
        
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>())
        {
            if (text.name == "time_num_text") time_text = text;
            if(text.name == "money_num_text") money_text = text;
            if(text.name == "enemies_num_text") enemies_text = text;
        }
        
        //set button values
        foreach (Button button in GetComponentsInChildren<Button>())
        {
            if (button.name == "next_button")
            {
                next_button = button;
            }
            else if (button.gameObject.CompareTag("health_up"))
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
            else if (button.gameObject.CompareTag("stab"))
            {
                button.GetComponentInChildren<TMP_Text>().text = stab_price.ToString() + " money";
                stab_button = button;
            }
            else if (button.gameObject.CompareTag("launch"))
            {
                button.GetComponentInChildren<TMP_Text>().text = launch_price.ToString() + " money";
                launch_button = button;
            }
            else if (button.gameObject.CompareTag("teleport"))
            {
                button.GetComponentInChildren<TMP_Text>().text = teleport_price.ToString() + " money";
                teleport_button = button;
            }
        }
    }
    
    private TMP_Text time_text;
    private TMP_Text money_text;
    private TMP_Text enemies_text;

    [NonSerialized] public Button health_button;
    [NonSerialized] public Button attack_button;
    //hold control to sprint
    [NonSerialized] public Button sprint_button;
    [NonSerialized] public Button null_knockback_button;
    [NonSerialized] public Button double_jump_button;
    [NonSerialized] public Button more_potions_button;
    //press c to dodge
    [NonSerialized] public Button dodge_button;
    //hold down attack for x seconds then release
    [NonSerialized] public Button sword_spin_button;
    //press down in midair
    [NonSerialized] public Button ground_pound_button;
    //press z while a directional button is pressed
    [NonSerialized] public Button stab_button;
    //press z while up is held
    [NonSerialized] public Button launch_button;
    //hold v then select a direction
    [NonSerialized] public Button teleport_button;
    
    //health up stuff - increases by 50 each time
    public int health_up_price = 100;
    public int total_health_upgrades = 5;
    [NonSerialized] public int health_upgrades_used = 0;
    
    //attack up stuff - increases by 1 each time
    public int attack_up_price = 200;
    public int total_attack_upgrades = 5;
    [NonSerialized] public int attack_upgrades_used = 0;
    
    //up to 3 potions - does not increase
    public int potion_up_price = 1000;
    public int total_potion_upgrades = 2;
    [NonSerialized] public int potion_upgrades_used = 0;
    
    //1 time
    public int sprint_price = 500;
    public int null_knockback_price = 500;
    public int double_jump_price = 300;
    public int dodge_price = 600;
    public int sword_spin_price = 3000;
    public int ground_pound_price = 2000;
    public int stab_price = 1000;
    public int launch_price = 1000;
    public int teleport_price = 4000;

    [NonSerialized] public int upgrades_bought = 0;
    
    //MAY NEED TO MOVE THIS TO AWAKE
    void Start()
    {
        //hide
        //GetComponent<Canvas>().enabled = false;
        
    }

    public void show_end_screen()
    {
        Time.timeScale = 0;

        //in_game_ui.instance.GetComponent<Canvas>().enabled = false;
        //GetComponent<Canvas>().enabled = true;
        
        time_text.text = in_game_ui.instance.get_time_survived(in_game_ui.instance.seconds_since_start);
        money_text.text = player.instance.money.ToString();
        enemies_text.text = player.instance.enemies_defeated.ToString();

        camera.instance.play_end_music();
        
        canvas_control.instance.game_to_upgrades();
    }
    
    //THIS MAKES NO SENSE
    
    //overall reset function
    //set player details to current max
    //reset enemy pools
    //this will be used for next run and return to title
    //trigger reset for in game ui
    public void full_reset()
    {
        //reset player - also resets in game ui
        player.instance.reset();
        
        //reset spawner
        spawner.instance.reset();

        canvas_control.instance.upgrades_to_game();
        //hide end of run ui
        //GetComponent<Canvas>().enabled = false;
        
        //next weather
        camera.instance.GetComponentInChildren<weather_machine>().next_state();
    }
    
    //restart button function
    public void next_run(bool fullreset = false)
    {
        //reset the scene
        //reset player
        //reset in game ui
        //hide self
        //reset timescale
        //next weather
        
        //if full reset is true, this is being used to move from pause to title
        //otherwise, this is being used from upgrades to game
        
        
        //SceneManager.LoadScene(0);
        
        full_reset();

        if (!fullreset)
        {
            //Debug.Log("setting ignore reload");
            Time.timeScale = 1;
            //title_buttons.instance.ignore_reload = true;
            
            //assuming data saved here
            in_game_ui.instance.show_saved();
        }
        else
        {
            
        }
        
        camera.instance.play_level_music();
    }
    
    private void subtract_money(int amount)
    {
        //decrease and validate money
        player.instance.money -= amount;
        if (player.instance.money < 0) player.instance.money = 0;
    }
    
    private bool buy_upgrade(int price)
    {
        if(!canvas_control.instance.use_controller) EventSystem.current.SetSelectedGameObject(null);
        
        if (player.instance.money >= price)
        {
            subtract_money(price);
            money_text.text = player.instance.money.ToString();
            ++upgrades_bought;
            return true;
        }
        return false;
    }

    private Button next_button;

    private void set_next_selected_button()
    {
        if (canvas_control.instance.use_controller)
        {
            GameObject current_selected = EventSystem.current.currentSelectedGameObject;
            foreach (Button button in GetComponentsInChildren<Button>())
            {
                if (button.gameObject.activeSelf && button.name != "next_button")
                {
                    EventSystem.current.SetSelectedGameObject(button.gameObject);
                    break;
                }
            }

            //revert to next if no others available
            if (EventSystem.current.currentSelectedGameObject == current_selected)
            {
                EventSystem.current.SetSelectedGameObject(next_button.gameObject);
            }
        }
    }
    

    //prices will double after purchase if there are further upgrades
    public void buy_health()
    {
        if (buy_upgrade(health_up_price))
        {
            //increase player health
            player.instance.max_health += 50;
            ++health_upgrades_used;
            
            if (health_upgrades_used >= total_health_upgrades)
            {
                //hide button
                health_button.gameObject.SetActive(false);
                set_next_selected_button();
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
        if (buy_upgrade(attack_up_price))
        {
            //increase attack
            ++player.instance.attack;
            ++attack_upgrades_used;
            
            if (attack_upgrades_used >= total_attack_upgrades)
            {
                attack_button.gameObject.SetActive(false);
                set_next_selected_button();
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
        if (buy_upgrade(sprint_price))
        {
            //sprint
            player.instance.can_sprint = true;
            sprint_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_null_knockback()
    {
        if (buy_upgrade(null_knockback_price))
        {
            player.instance.knockback_immune = true;
            null_knockback_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_double_jump()
    {
        if (buy_upgrade(double_jump_price))
        {
            //double jump
            player.instance.can_double_jump = true;
            double_jump_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_potion()
    {
        if (buy_upgrade(potion_up_price))
        {
            ++player.instance.max_potions;
            ++potion_upgrades_used;
            
            if (potion_upgrades_used >= total_potion_upgrades)
            {
                more_potions_button.gameObject.SetActive(false);
                set_next_selected_button();
            }
        }
    }

    public void buy_dodge()
    {
        if (buy_upgrade(dodge_price))
        {
            player.instance.can_dodge = true;
            dodge_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_sword_spin()
    {
        if (buy_upgrade(sword_spin_price))
        {
            player.instance.sword.can_sword_spin = true;
            sword_spin_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_ground_pound()
    {
        if (buy_upgrade(ground_pound_price))
        {
            player.instance.can_ground_pound = true;
            ground_pound_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_stab()
    {
        if (buy_upgrade(stab_price))
        {
            player.instance.sword.can_stab = true;
            stab_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_launch()
    {
        if (buy_upgrade(launch_price))
        {
            player.instance.sword.can_launch = true;
            launch_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_teleport()
    {
        if (buy_upgrade(teleport_price))
        {
            player.instance.sword.can_teleport = true;
            teleport_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void update_multiple_upgrade_buttons(int health, int attack, int potion)
    {
        Debug.Log("updating multiple upgrade buttons");
        //health
        health_upgrades_used = health;
        if (health_upgrades_used >= total_health_upgrades) health_button.gameObject.SetActive(false);
        else
        {
            health_button.gameObject.SetActive(true);
            
            //------------------------------------------------------FIX THIS
            health_up_price = 5;
            //calculate what the current price should be
            for (int i = 0; i < health_upgrades_used; ++i)
            {
                health_up_price *= 2;
            }
            //Debug.Log("updated health cost was " + health_up_price);
            
            //update text
            health_button.GetComponentInChildren<TMP_Text>().text = health_up_price.ToString() + " money";
        }
        
        //attack
        attack_upgrades_used = attack;
        if (attack_upgrades_used >= total_attack_upgrades) attack_button.gameObject.SetActive(false);
        else
        {
            attack_button.gameObject.SetActive(true);

            attack_up_price = 10;
            for (int i = 0; i < attack_upgrades_used; ++i)
            {
                attack_up_price *= 2;
            }
            //Debug.Log("updated attack price was " + attack_up_price);
            
            attack_button.GetComponentInChildren<TMP_Text>().text = attack_up_price.ToString() + " money";
        }
        
        //potions
        potion_upgrades_used = potion;
        if(potion_upgrades_used >= total_potion_upgrades) more_potions_button.gameObject.SetActive(false);
        else more_potions_button.gameObject.SetActive(true);
    }
}
