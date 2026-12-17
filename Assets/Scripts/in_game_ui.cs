using System;
using System.Collections;
using TMPro;
using UnityEditor.Toolbars;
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
        
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>())
        {
            if(text.name == "health_text") health_text = text;
            if (text.name == "money_text") money_text = text;
            else if (text.name == "potion_text") potion_text = text;
            else if (text.name == "timer_text") timer_text = text;
        }

        foreach (GameObject bar in FindObjectsByType<GameObject>())
        {
            if (bar.CompareTag("health_bar"))
            {
                health_bar = bar;
                foreach (Image img in GetComponentsInChildren<Image>())
                {
                    if (img.CompareTag("bar_front"))
                    {
                        health_bar_front = img;
                        health_bar_max_width = img.transform.localScale.x;
                        health_bar_initial_x = img.transform.position.x;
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
    
    public TMP_Text money_text;
    public TMP_Text potion_text;
    public TMP_Text timer_text;

    private bool waiting_for_second = false;
    private int seconds_since_start = 0;
    
    IEnumerator seconds_update()
    {
        waiting_for_second = true;
        yield return new WaitForSeconds(1);
        ++seconds_since_start;
        //update text
        timer_text.text = get_time_survived();
        waiting_for_second = false;
    }
    
    public String get_time_survived()
    {
        int minutes = seconds_since_start / 60;
        int seconds = seconds_since_start - (minutes * 60);
        String seconds_string = "";
        if (seconds < 10) seconds_string += "0";
        seconds_string += seconds.ToString();

        return minutes.ToString() + ":" + seconds_string;
    }
    
    public void reset()
    {
        health_text.text = "health: " + player.instance.health;
        health_bar_front.transform.localScale = new Vector2(health_bar_max_width, health_bar_front.transform.localScale.y);
        health_bar_front.transform.position = new Vector2(health_bar_initial_x, health_bar_front.transform.position.y);
        
        money_text.text = "money: " + player.instance.money;
        potion_text.text = "potions: " + player.instance.potions;
        timer_text.text = "0:00";
        seconds_since_start = 0;
        
        StopAllCoroutines();
        StartCoroutine(seconds_update());

        GetComponent<Canvas>().enabled = true;
    }

    void Update()
    {
        if (!waiting_for_second) StartCoroutine(seconds_update());
    }

    //only works if width is 100
    public void update_health_bar()
    {
        float percentage = ((float)player.instance.health / player.instance.max_health) * 100.0f;
        health_bar_front.transform.localScale = new Vector2((percentage / 100.0f) * health_bar_max_width, health_bar_front.transform.localScale.y);
        health_bar_front.transform.position = new Vector2(health_bar_initial_x - (100 - percentage), health_bar_front.transform.position.y);
    }
}
