using System;
using UnityEngine;
using UnityEngine.Serialization;

public class camera : MonoBehaviour
{
    public static camera instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }
    
    public player player;
    private int CAMERA_Z = -10;

    public float x_left_limit = -10.0f;
    public float x_right_limit = 20.0f;
    public float y_player_upper_limit = 5.0f;
    public float y_player_lower_limit = -1.0f;
    
    [NonSerialized] public float world_width;

    void Start()
    {
        world_width = GetComponent<Camera>().orthographicSize *  GetComponent<Camera>().aspect;
    }

    void Update()
    {
        transform.position = new Vector3(player.transform.position.x, 0, CAMERA_Z);
        
        if(transform.position.x - world_width < x_left_limit) transform.position = new Vector3(x_left_limit + world_width, transform.position.y, transform.position.z);
        else if(transform.position.x + world_width > x_right_limit) transform.position = new Vector3(x_right_limit - world_width, transform.position.y, transform.position.z);
        if (player.transform.position.y >= y_player_upper_limit)
        {
            //set camera y to difference between player y and limit
            transform.position = new Vector3(transform.position.x, player.transform.position.y - y_player_upper_limit, transform.position.z);
        }
        else if(player.transform.position.y <= y_player_lower_limit) transform.position = new Vector3(transform.position.x, player.transform.position.y - y_player_lower_limit, transform.position.z);
    }
}
