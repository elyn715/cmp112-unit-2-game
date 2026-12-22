using System;
using Unity.VisualScripting;
using UnityEngine;

//this assumes that 50 health is added per upgrade, 1 attack and 1 potion

[System.Serializable] struct PlayerSave
{
    //data to save
    public int player_money;
    public int player_total_runs;
    public int player_total_time;
    public int upgrades_bought;
    
    public int health_ups;
    public int attack_ups;
    public int potion_ups;
    public bool sprint;
    public bool null_knockback;
    public bool ground_pound;
    public bool launch;
    public bool double_jump;
    public bool dodge;
    public bool sword_spin;
    public bool stab;
    public bool teleport;

    public float volume;

    public bool data_saved;

    //init values
    PlayerSave(int ignore = 0)
    {
        player_money = 0;
        player_total_runs = 0;
        player_total_time = 0;

        upgrades_bought = 0;
        
        health_ups = 0;
        attack_ups = 0;
        potion_ups = 0;
        sprint = false;
        null_knockback = false;
        ground_pound = false;
        launch = false;
        double_jump = false;
        dodge = false;
        sword_spin = false;
        stab = false;
        teleport = false;
        
        volume = 1.0f;

        data_saved = false;
    }

    //reset values
    public void reset_player()
    {
        player_money = 0;
        player_total_runs = 0;
        player_total_time = 0;

        upgrades_bought = 0;
        
        health_ups = 0;
        attack_ups = 0;
        potion_ups = 0;
        sprint = false;
        null_knockback = false;
        ground_pound = false;
        launch = false;
        double_jump = false;
        dodge = false;
        sword_spin = false;
        stab = false;
        teleport = false;

        data_saved = false;
    }
}

public class save_data : MonoBehaviour
{
    public static save_data instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            load_volume();
        }
        else Destroy(gameObject);
    }
    
    //data
    [SerializeField] private PlayerSave data = new PlayerSave();

    public void save_volume()
    {
        //save volume
        data.volume = camera.instance.GetComponentInChildren<AudioSource>().volume;
        PlayerPrefs.SetFloat("volume", data.volume);
    }

    //get values
    public float get_volume() {return data.volume;}
    public bool get_data_saved_state() {return data.data_saved;}
    public int get_deaths() {return data.player_total_runs;}
    public int get_upgrades_bought() {return data.upgrades_bought;}
    public int get_time() {return data.player_total_time;}

    //load data
    public void load_player_data()
    {
        //will be called once when the game starts
        data.player_money = PlayerPrefs.GetInt("player_money");
        data.player_total_runs = PlayerPrefs.GetInt("player_total_runs");
        data.player_total_time = PlayerPrefs.GetInt("player_total_time");
        data.upgrades_bought = PlayerPrefs.GetInt("upgrades_bought");
        
        data.health_ups = PlayerPrefs.GetInt("health_ups");
        data.attack_ups = PlayerPrefs.GetInt("attack_ups");
        data.potion_ups = PlayerPrefs.GetInt("potion_ups");
        data.sprint = Convert.ToBoolean(PlayerPrefs.GetInt("sprint"));
        data.null_knockback = Convert.ToBoolean(PlayerPrefs.GetInt("null_knockback"));
        data.ground_pound = Convert.ToBoolean(PlayerPrefs.GetInt("ground_pound"));
        data.launch = Convert.ToBoolean(PlayerPrefs.GetInt("launch"));
        data.double_jump = Convert.ToBoolean(PlayerPrefs.GetInt("double_jump"));
        data.dodge = Convert.ToBoolean(PlayerPrefs.GetInt("dodge"));
        data.sword_spin = Convert.ToBoolean(PlayerPrefs.GetInt("sword_spin"));
        data.stab = Convert.ToBoolean(PlayerPrefs.GetInt("stab"));
        data.teleport = Convert.ToBoolean(PlayerPrefs.GetInt("teleport"));
        data.data_saved = Convert.ToBoolean(PlayerPrefs.GetInt("data_saved"));
        
        //assign to player
        sync_player();
        
        //update ui
        sync_ui();
    }

    //load volume
    private void load_volume()
    {
        data.volume = PlayerPrefs.GetFloat("volume");
        foreach (AudioSource source in camera.instance.GetComponentsInChildren<AudioSource>())
        {
            source.volume = data.volume;
        }
    }
    
    //data will only be saved at the end of each run where it is likely that a few parameters need to be changed, so i will use a single method to update all data.
    public void save_player_data()
    {
        //update data
        data.player_money = player.instance.money;
        data.player_total_runs = player.instance.deaths;
        data.player_total_time += in_game_ui.instance.seconds_since_start;
        data.upgrades_bought = upgrades.instance.upgrades_bought;
        
        data.health_ups = upgrades.instance.health_upgrades_used;
        data.attack_ups = upgrades.instance.attack_upgrades_used;
        data.potion_ups = upgrades.instance.potion_upgrades_used;
        data.sprint = player.instance.can_sprint;
        data.null_knockback = player.instance.knockback_immune;
        data.ground_pound = player.instance.can_ground_pound;
        data.launch = player.instance.sword.can_launch;
        data.double_jump = player.instance.can_double_jump;
        data.dodge = player.instance.can_dodge;
        data.sword_spin = player.instance.sword.can_sword_spin;
        data.stab = player.instance.sword.can_stab;
        data.teleport = player.instance.sword.can_teleport;
        data.data_saved = true;
        
        //save data
        PlayerPrefs.SetInt("player_money", data.player_money);
        PlayerPrefs.SetInt("player_total_runs", data.player_total_runs);
        PlayerPrefs.SetInt("player_total_time", data.player_total_time);
        PlayerPrefs.SetInt("upgrades_bought",  data.upgrades_bought);
        
        PlayerPrefs.SetInt("health_ups", data.health_ups);
        PlayerPrefs.SetInt("attack_ups", data.attack_ups);
        PlayerPrefs.SetInt("potion_ups", data.potion_ups);
        PlayerPrefs.SetInt("sprint", Convert.ToInt16(data.sprint));
        PlayerPrefs.SetInt("null_knockback", Convert.ToInt16(data.null_knockback));
        PlayerPrefs.SetInt("ground_pound", Convert.ToInt16(data.ground_pound));
        PlayerPrefs.SetInt("launch", Convert.ToInt16(data.launch));
        PlayerPrefs.SetInt("double_jump", Convert.ToInt16(data.double_jump));
        PlayerPrefs.SetInt("dodge", Convert.ToInt16(data.dodge));
        PlayerPrefs.SetInt("sword_spin", Convert.ToInt16(data.sword_spin));
        PlayerPrefs.SetInt("stab", Convert.ToInt16(data.stab));
        PlayerPrefs.SetInt("teleport", Convert.ToInt16(data.teleport));
        PlayerPrefs.SetInt("data_saved", Convert.ToInt16(data.data_saved));

        //show text
        in_game_ui.instance.show_saved();
    }

    //reset data
    public void reset_player_data()
    {
        //reset and update player
        data.reset_player();
        sync_player(true);
        
        //update ui
        sync_ui();
        
        //delete player data, keep volume
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetFloat("volume", data.volume);
    }

    private void sync_ui()
    {
        //update ui
        upgrades.instance.update_multiple_upgrade_buttons(data.health_ups, data.attack_ups, data.potion_ups);
        upgrades.instance.sprint_button.gameObject.SetActive(!data.sprint);
        upgrades.instance.null_knockback_button.gameObject.SetActive(!data.null_knockback);
        upgrades.instance.ground_pound_button.gameObject.SetActive(!data.ground_pound);
        upgrades.instance.launch_button.gameObject.SetActive(!data.launch);
        upgrades.instance.double_jump_button.gameObject.SetActive(!data.double_jump);
        upgrades.instance.dodge_button.gameObject.SetActive(!data.dodge);
        upgrades.instance.sword_spin_button.gameObject.SetActive(!data.sword_spin);
        upgrades.instance.stab_button.gameObject.SetActive(!data.stab);
        upgrades.instance.teleport_button.gameObject.SetActive(!data.teleport);
    }

    private void sync_player(bool fullreset = false)
    {
        //update player with save data
        player.instance.money = data.player_money;
        player.instance.deaths = data.player_total_runs;
        upgrades.instance.upgrades_bought = data.upgrades_bought;

        //multiple upgrade parameters
        if (fullreset)
        {
            player.instance.max_health = 50;
            player.instance.attack = 1;
            player.instance.max_potions = 1;
        }
        player.instance.max_health += data.health_ups * 50;
        player.instance.attack += data.attack_ups;
        player.instance.max_potions += data.potion_ups;
        
        player.instance.health = player.instance.max_health;
        player.instance.potions = player.instance.max_potions;
        
        //single upgrades
        player.instance.can_sprint = data.sprint;
        player.instance.knockback_immune = data.null_knockback;
        player.instance.can_ground_pound = data.ground_pound;
        player.instance.sword.can_launch = data.launch;
        player.instance.can_double_jump = data.double_jump;
        player.instance.can_dodge = data.dodge;
        player.instance.sword.can_sword_spin = data.sword_spin;
        player.instance.sword.can_stab = data.stab;
        player.instance.sword.can_teleport = data.teleport;
    }
}
