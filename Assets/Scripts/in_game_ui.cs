using System;
using System.Collections;
using TMPro;
using UnityEngine;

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
            else if (text.name == "money_text") money_text = text;
            else if (text.name == "potion_text") potion_text = text;
            else if (text.name == "timer_text") timer_text = text;
        }
    }

    public TMP_Text health_text;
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
}
