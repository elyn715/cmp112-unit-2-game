using UnityEngine;

public class camera : MonoBehaviour
{
    public player player;
    private int CAMERA_Z = -10;

    public float x_left_limit = -10.0f;
    public float x_right_limit = 20.0f;

    private float world_width;

    void Start()
    {
        world_width = GetComponent<Camera>().orthographicSize *  GetComponent<Camera>().aspect;
    }

    void Update()
    {
        transform.position = new Vector3(player.transform.position.x, 0, CAMERA_Z);
        
        if(transform.position.x - world_width < x_left_limit) transform.position = new Vector3(x_left_limit + world_width, transform.position.y, transform.position.z);
        else if(transform.position.x + world_width > x_right_limit) transform.position = new Vector3(x_right_limit - world_width, transform.position.y, transform.position.z);
    }
}
