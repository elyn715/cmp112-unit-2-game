using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class in_game_ui : MonoBehaviour
{
    public static in_game_ui instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
        
        //get health bar details
        health_bar_max_width = health_bar_front.transform.localScale.x;
        health_bar_initial_x = health_bar_front.transform.position.x;
        
        //get enemy bar details
        enemy_bar_max_width = enemy_bar_front.transform.localScale.x;
        enemy_bar_initial_x = enemy_bar_front.transform.position.x;
        enemy_bar_front.transform.localScale = new Vector2(0, enemy_bar_front.transform.localScale.y);
        
        //hide saved text
        saved_text.enabled = false;
    }

    //health bar details
    [SerializeField] private TMP_Text health_text;
    [SerializeField] private Image health_bar_front;
    private float health_bar_max_width = 0.0f;
    private float health_bar_initial_x = 0.0f;

    //enemy bar details
    [SerializeField]  private Image enemy_bar_front;
    private float enemy_bar_max_width = 0.0f;
    private float enemy_bar_initial_x = 0.0f;
    
    //text
    [SerializeField] private TMP_Text money_text;
    [SerializeField] private TMP_Text potion_text;
    [SerializeField] private TMP_Text timer_text;
    [SerializeField] private TMP_Text saved_text;
    [NonSerialized] private bool saved_text_pending = false;
    
    //timing
    [NonSerialized] public int seconds_since_start = 0;
    private bool timer_start_pending = false;
    private bool waiting_for_second = false;

    //show saved text
    public void show_saved() {saved_text_pending = true;}
    
    //update money and potion text
    public void update_money_potions()
    {
        money_text.text = player.instance.money + " money";
        potion_text.text = player.instance.potions + " potions";
    }
    
    //update seconds text
    IEnumerator seconds_update()
    {
        waiting_for_second = true;
        
        //wait 1 second
        yield return new WaitForSeconds(1);
        ++seconds_since_start;
        
        //update text
        timer_text.text = get_time_survived(seconds_since_start);
        waiting_for_second = false;
    }
    
    //get the time since the start in the format 00:00
    public String get_time_survived(int time)
    {
        //split into minutes and seconds
        int minutes = time / 60;
        int seconds = time - (minutes * 60);
        
        //construct string
        //get the seconds part - add an extra 0 if less than 10
        String seconds_string = "";
        if (seconds < 10) seconds_string += "0";
        seconds_string += seconds.ToString();

        return minutes.ToString() + ":" + seconds_string;
    }
    
    //reset ui
    public void reset()
    {
        //reset bars
        update_health_bar();
        update_enemy_bar();
        
        //reset money and potion text
        update_money_potions();
        
        //reset timer
        timer_text.text = "0:00";
        seconds_since_start = 0;
        StopAllCoroutines();
        timer_start_pending = true;
    }

    void Update()
    {
        //run timer
        if (!waiting_for_second) StartCoroutine(seconds_update());
        
        //show saved text
        if(saved_text_pending) StartCoroutine(show_saved_text());

        //start timer if needed
        if (timer_start_pending)
        {
            timer_start_pending = false;
            StartCoroutine(seconds_update());
        }
    }
    
    //update bar text and width
    public void update_health_bar()
    {
        //update text
        health_text.text = player.instance.health.ToString();
        
        //update front image width
        float percentage = ((float)player.instance.health / player.instance.max_health) * 100.0f;
        health_bar_front.transform.localScale = new Vector2((percentage / 100.0f) * health_bar_max_width, health_bar_front.transform.localScale.y);
        health_bar_front.transform.position = new Vector2(health_bar_initial_x - (200 - (percentage * 2)), health_bar_front.transform.position.y);
    }

    //update bar width
    public void update_enemy_bar()
    {
        //update front image width
        float percentage = ((float)player.instance.enemies_defeated / player.instance.enemy_target_count) * 100.0f;
        enemy_bar_front.transform.localScale = new Vector2((percentage / 100.0f) * enemy_bar_max_width, enemy_bar_front.transform.localScale.y); 
        enemy_bar_front.transform.position = new Vector2(enemy_bar_initial_x + (200 - (percentage * 2)), enemy_bar_front.transform.position.y);
    }

    //show saved text for 1 second
    IEnumerator show_saved_text()
    {
        //show text, wait 1 second, hide text
        saved_text.enabled = true;
        yield return new WaitForSeconds(1);
        saved_text.enabled = false;
        saved_text_pending = false;
    }
}
