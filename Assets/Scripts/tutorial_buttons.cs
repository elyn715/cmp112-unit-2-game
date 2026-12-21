using UnityEngine;

public class tutorial_buttons : MonoBehaviour
{
    public static tutorial_buttons instance;
    
    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
        //GetComponent<Canvas>().enabled = false;
    }
}
