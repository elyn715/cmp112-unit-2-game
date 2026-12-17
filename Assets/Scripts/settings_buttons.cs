using System;
using UnityEngine;

public class settings_buttons : MonoBehaviour
{
    public static settings_buttons instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
        
        GetComponent<Canvas>().enabled = false;
    }
    
    //will return to the title in this state
    [NonSerialized] public bool was_opened_by_title = true;
    
    public void reset_data()
    {
        Debug.Log("reset data stuff");
    }

    public void return_button()
    {
        //return to the canvas that opened this one
        if (was_opened_by_title)
        {
            //show title
            title_buttons.instance.GetComponent<Canvas>().enabled = true;
        }
        else pause_buttons.instance.GetComponent<Canvas>().enabled = true;

        //hide self
        GetComponent<Canvas>().enabled = false;
    }
}
