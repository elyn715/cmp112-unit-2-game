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
}
