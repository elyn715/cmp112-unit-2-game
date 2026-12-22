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
        
        //get text
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>())
        {
            if (text.name == "time_num_text") time_text = text;
            if(text.name == "money_num_text") money_text = text;
            if(text.name == "enemies_num_text") enemies_text = text;
        }
        
        //save buttons and set text
        foreach (Button button in GetComponentsInChildren<Button>())
        {
            if (button.CompareTag("next_run"))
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
    
    //text
    private TMP_Text time_text;
    private TMP_Text money_text;
    private TMP_Text enemies_text;

    //buttons
    private Button next_button;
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
    
    public void show_end_screen()
    {
        //update text
        time_text.text = in_game_ui.instance.get_time_survived(in_game_ui.instance.seconds_since_start);
        money_text.text = player.instance.money.ToString();
        enemies_text.text = player.instance.enemies_defeated.ToString();
        
        //show screen
        canvas_control.instance.game_to_upgrades();
    }
    
    private void subtract_money(int amount)
    {
        //decrease and validate money
        player.instance.money -= amount;
        if (player.instance.money < 0) player.instance.money = 0;
    }
    
    private bool buy_upgrade(int price)
    {
        //delesect if no controller in use
        if(!canvas_control.instance.use_controller) EventSystem.current.SetSelectedGameObject(null);
        
        //buy upgrade if player has the money
        if (player.instance.money >= price)
        {
            //take player money, update money text
            subtract_money(price);
            money_text.text = player.instance.money.ToString();
            ++upgrades_bought;
            return true;
        }
        return false;
    }

    //set selected button to the next active button for controller
    private void set_next_selected_button()
    {
        if (canvas_control.instance.use_controller)
        {
            //get current selected
            GameObject current_selected = EventSystem.current.currentSelectedGameObject;
            foreach (Button button in GetComponentsInChildren<Button>())
            {
                //set to selected if active and not the next button
                if (button.gameObject.activeSelf && !button.CompareTag("next_run"))
                {
                    EventSystem.current.SetSelectedGameObject(button.gameObject);
                    break;
                }
            }

            //revert to next if no others available
            if (EventSystem.current.currentSelectedGameObject == current_selected) EventSystem.current.SetSelectedGameObject(next_button.gameObject);
        }
    }
    
    //prices will double after purchase if there are further upgrades
    public void buy_health()
    {
        //if player has enough money
        if (buy_upgrade(health_up_price))
        {
            //give player upgrade
            player.instance.max_health += 50;
            ++health_upgrades_used;
            
            //hide button if all upgrades purchased
            if (health_upgrades_used >= total_health_upgrades)
            {
                health_button.gameObject.SetActive(false);
                set_next_selected_button();
            }
            //otherwise increase price
            else
            {
                health_up_price *= 2;
                health_button.GetComponentInChildren<TMP_Text>().text = health_up_price.ToString() + " money";
            }
        }
    }
    
    public void buy_attack()
    {
        //if player has enough money
        if (buy_upgrade(attack_up_price))
        {
            //give player upgrade
            ++player.instance.attack;
            ++attack_upgrades_used;
            
            //hide button if all upgrades purchased
            if (attack_upgrades_used >= total_attack_upgrades)
            {
                attack_button.gameObject.SetActive(false);
                set_next_selected_button();
            }
            //otherwise increase price
            else
            {
                attack_up_price *= 2;
                attack_button.GetComponentInChildren<TMP_Text>().text = attack_up_price.ToString() + " money";
            }
        }
    }

    public void buy_sprint()
    {
        //if player has enough money
        if (buy_upgrade(sprint_price))
        {
            //give player upgrade, hide button, set selected for controller
            player.instance.can_sprint = true;
            sprint_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_null_knockback()
    {
        //if player has enough money
        if (buy_upgrade(null_knockback_price))
        {
            //give player upgrade, hide button, set selected for controller
            player.instance.knockback_immune = true;
            null_knockback_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_double_jump()
    {
        //if player has enough money
        if (buy_upgrade(double_jump_price))
        {
            //give player upgrade, hide button, set selected for controller
            player.instance.can_double_jump = true;
            double_jump_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_potion()
    {
        //if player has enough money
        if (buy_upgrade(potion_up_price))
        {
            //give player upgrade
            ++player.instance.max_potions;
            ++potion_upgrades_used;
            
            //hide button if all upgrades purchased
            if (potion_upgrades_used >= total_potion_upgrades)
            {
                more_potions_button.gameObject.SetActive(false);
                set_next_selected_button();
            }
        }
    }

    public void buy_dodge()
    {
        //if player has enough money
        if (buy_upgrade(dodge_price))
        {
            //give player upgrade, hide button, set selected for controller
            player.instance.can_dodge = true;
            dodge_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_sword_spin()
    {
        //if player has enough money
        if (buy_upgrade(sword_spin_price))
        {
            //give player upgrade, hide button, set selected for controller
            player.instance.sword.can_sword_spin = true;
            sword_spin_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_ground_pound()
    {
        //if player has enough money
        if (buy_upgrade(ground_pound_price))
        {
            //give player upgrade, hide button, set selected for controller
            player.instance.can_ground_pound = true;
            ground_pound_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_stab()
    {
        //if player has enough money
        if (buy_upgrade(stab_price))
        {
            //give player upgrade, hide button, set selected for controller
            player.instance.sword.can_stab = true;
            stab_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_launch()
    {
        //if player has enough money
        if (buy_upgrade(launch_price))
        {
            //give player upgrade, hide button, set selected for controller
            player.instance.sword.can_launch = true;
            launch_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    public void buy_teleport()
    {
        //if player has enough money
        if (buy_upgrade(teleport_price))
        {
            //give player upgrade, hide button, set selected for controller
            player.instance.sword.can_teleport = true;
            teleport_button.gameObject.SetActive(false);
            set_next_selected_button();
        }
    }

    //used to update button values for health, attack and potions after loading new player data
    public void update_multiple_upgrade_buttons(int health, int attack, int potion)
    {
        //health
        health_upgrades_used = health;
        //hide if all upgrades purchased
        if (health_upgrades_used >= total_health_upgrades) health_button.gameObject.SetActive(false);
        else
        {
            health_button.gameObject.SetActive(true);
            health_up_price = 5;
            
            //calculate what the current price should be
            for (int i = 0; i < health_upgrades_used; ++i)
            {
                health_up_price *= 2;
            }
            
            //update text
            health_button.GetComponentInChildren<TMP_Text>().text = health_up_price.ToString() + " money";
        }
        
        //attack
        attack_upgrades_used = attack;
        //hide if all upgrades purchased
        if (attack_upgrades_used >= total_attack_upgrades) attack_button.gameObject.SetActive(false);
        else
        {
            attack_button.gameObject.SetActive(true);
            attack_up_price = 10;
            
            //calculate what the current price should be
            for (int i = 0; i < attack_upgrades_used; ++i)
            {
                attack_up_price *= 2;
            }
            
            //update text
            attack_button.GetComponentInChildren<TMP_Text>().text = attack_up_price.ToString() + " money";
        }
        
        //potions
        potion_upgrades_used = potion;
        ////hide if all upgrades purchased
        if(potion_upgrades_used >= total_potion_upgrades) more_potions_button.gameObject.SetActive(false);
        else more_potions_button.gameObject.SetActive(true);
    }
}
