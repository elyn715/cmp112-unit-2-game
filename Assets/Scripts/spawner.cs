using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class spawner : MonoBehaviour
{
    [SerializeField] public List<Vector3> spawn_points;
    //spawn a new enemy every second
    public float spawn_interval = 1.0f;
    
    //private Vector3 default_spawn = new Vector3(0, 2, 0);
    private bool waiting = false;
    //private int list_index = 0;

    public float stage_left_x_limit = 0.0f;
    public float stage_right_x_limit = 0.0f;
    private bool last_used_right = false;
    
    public enemy enemy_type;

    IEnumerator spawn_enemy()
    {
        //check the possible spawn points - either side of the player camera
        //if one is avaiable - off screen,
        //use that one
        //try to use the other one next time, but just use that one again if the other is unavailable
        
        //start with right

        float camera_left_spawn = camera.instance.transform.position.x - camera.instance.world_width - 1.0f;
        float camera_right_spawn = camera.instance.transform.position.x + camera.instance.world_width + 1.0f;

        if (last_used_right)
        {
            //check left, use if available
            if (camera_left_spawn > stage_left_x_limit)
            {
                //use
                Instantiate(enemy_type, new Vector3(camera_left_spawn, 2, 0), transform.rotation);
                last_used_right = false;
            }
            else
            {
                //use right
                Instantiate(enemy_type, new Vector3(camera_right_spawn, 2, 0), transform.rotation);
            }
        }
        else
        {
            if (camera_right_spawn < stage_right_x_limit)
            {
                //use
                Instantiate(enemy_type, new Vector3(camera_right_spawn, 2, 0), transform.rotation);
                last_used_right = true;
            }
            else
            {
                //use left
                Instantiate(enemy_type, new Vector3(camera_left_spawn, 2, 0), transform.rotation);
            }
        }
        
        /*if (spawn_points.Count > 0)
        {
            Instantiate(enemy_type, spawn_points[list_index], transform.rotation);
            if(list_index + 1 < spawn_points.Count) ++list_index;
            else list_index = 0;
        }
        else Instantiate(enemy_type, default_spawn, transform.rotation);*/
        waiting = true;
        yield return new WaitForSeconds(spawn_interval);
        waiting = false;
    }
    
    void Update()
    {
        if (!waiting)
        {
            StartCoroutine(spawn_enemy());
        }
    }
}
