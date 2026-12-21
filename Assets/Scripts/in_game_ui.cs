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
        Debug.Log("in game ui awake");
        
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
        
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>())
        {
            if(text.name == "health_text") health_text = text;
            else if (text.name == "money_text") money_text = text;
            else if (text.name == "potion_text") potion_text = text;
            else if (text.name == "timer_text") timer_text = text;
            else if (text.name == "saved_text") saved_text = text;
        }

        saved_text.enabled = false;

        foreach (GameObject bar in FindObjectsByType<GameObject>())
        {
            if (bar.CompareTag("health_bar"))
            {
                //Debug.Log("health bar found");
                health_bar = bar;
                foreach (Image img in bar.GetComponentsInChildren<Image>())
                {
                    if (img.CompareTag("bar_front"))
                    {
                        health_bar_front = img;
                        health_bar_max_width = img.transform.localScale.x;
                        health_bar_initial_x = img.transform.position.x;
                    }
                }
            }
            else if (bar.CompareTag("enemy_bar"))
            {
                //Debug.Log("enemy bar found");
                foreach (Image img in bar.GetComponentsInChildren<Image>())
                {
                    if (img.CompareTag("bar_front"))
                    {
                        enemy_bar_front = img;
                        enemy_bar_max_width =  img.transform.localScale.x;
                        enemy_bar_initial_x = img.transform.position.x;
                        
                        enemy_bar_front.transform.localScale = new Vector2(0, enemy_bar_front.transform.localScale.y);
                    }
                }
            }
        }
    }

    public TMP_Text health_text;
    private GameObject health_bar;
    private Image health_bar_front;
    private float health_bar_max_width = 0.0f;
    private float health_bar_initial_x = 0.0f;

    private Image enemy_bar_front;
    private float enemy_bar_max_width = 0.0f;
    private float enemy_bar_initial_x = 0.0f;
    
    public TMP_Text money_text;
    public TMP_Text potion_text;
    public TMP_Text timer_text;

    private bool waiting_for_second = false;
    [NonSerialized] public int seconds_since_start = 0;

    private TMP_Text saved_text;
    [NonSerialized] public bool saved_text_pending = false;
    
    IEnumerator seconds_update()
    {
        waiting_for_second = true;
        yield return new WaitForSeconds(1);
        ++seconds_since_start;
        //update text
        timer_text.text = get_time_survived(seconds_since_start);
        waiting_for_second = false;
    }
    
    public String get_time_survived(int time)
    {
        int minutes = time / 60;
        int seconds = time - (minutes * 60);
        String seconds_string = "";
        if (seconds < 10) seconds_string += "0";
        seconds_string += seconds.ToString();

        return minutes.ToString() + ":" + seconds_string;
    }

    [NonSerialized] public bool timer_start_pending = false;
    
    public void reset()
    {
        health_text.text = player.instance.health.ToString();
        health_bar_front.transform.localScale = new Vector2(health_bar_max_width, health_bar_front.transform.localScale.y);
        health_bar_front.transform.position = new Vector2(health_bar_initial_x, health_bar_front.transform.position.y);

        enemy_bar_front.transform.localScale = new Vector2(0, enemy_bar_front.transform.localScale.y);
        enemy_bar_front.transform.position = new Vector2(enemy_bar_initial_x, enemy_bar_front.transform.position.y);
        
        money_text.text = player.instance.money + " money";
        potion_text.text = player.instance.potions + " potions";
        timer_text.text = "0:00";
        seconds_since_start = 0;
        
        StopAllCoroutines();
        //StartCoroutine(seconds_update());
        timer_start_pending = true;
    }

    void Update()
    {
        if (!waiting_for_second) StartCoroutine(seconds_update());
        if(saved_text_pending) StartCoroutine(show_saved_text());

        if (timer_start_pending)
        {
            timer_start_pending = false;
            StartCoroutine(seconds_update());
        }
    }

    //only works if width is 100
    public void update_health_bar()
    {
        float percentage = ((float)player.instance.health / player.instance.max_health) * 100.0f;
        health_bar_front.transform.localScale = new Vector2((percentage / 100.0f) * health_bar_max_width, health_bar_front.transform.localScale.y);
        health_bar_front.transform.position = new Vector2(health_bar_initial_x - (200 - (percentage * 2)), health_bar_front.transform.position.y);
    }

    public void update_enemy_bar()
    {
        float percentage = ((float)player.instance.enemies_defeated / player.instance.enemy_target_count) * 100.0f;
        enemy_bar_front.transform.localScale = new Vector2((percentage / 100.0f) * enemy_bar_max_width, enemy_bar_front.transform.localScale.y); 
        enemy_bar_front.transform.position = new Vector2(enemy_bar_initial_x + (200 - (percentage * 2)), enemy_bar_front.transform.position.y);
    }

    IEnumerator show_saved_text()
    {
        saved_text.enabled = true;
        yield return new WaitForSeconds(1);
        saved_text.enabled = false;
        saved_text_pending = false;
    }
}
