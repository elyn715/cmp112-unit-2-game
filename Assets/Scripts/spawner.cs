using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class spawner : MonoBehaviour
{
    //spawn a new enemy every second
    public float spawn_interval = 1.0f;
    private bool waiting = false;

    public float stage_left_x_limit = 0.0f;
    public float stage_right_x_limit = 0.0f;
    private bool last_used_right = false;
    
    public enemy enemy_type;

    private bool interval_increase_waiting = true;
    public float interval_increase_rate = 2.0f;

    private IEnumerator increase_interval()
    {
        interval_increase_waiting = true;
        yield return new WaitForSeconds(interval_increase_rate);
        spawn_interval *= 0.8f;
        interval_increase_waiting = false;
    }
    
    void Start()
    {
        StartCoroutine(increase_interval());
    }
    
    IEnumerator spawn_enemy()
    {
        float camera_left_spawn = camera.instance.transform.position.x - camera.instance.world_width - 1.0f;
        float camera_right_spawn = camera.instance.transform.position.x + camera.instance.world_width + 1.0f;

        if (last_used_right)
        {
            if (camera_left_spawn > stage_left_x_limit)
            {
                //use left
                Instantiate(enemy_type, new Vector3(camera_left_spawn, 2, 0), transform.rotation);
                last_used_right = false;
            }
            else Instantiate(enemy_type, new Vector3(camera_right_spawn, 2, 0), transform.rotation); //use right
        }
        else
        {
            if (camera_right_spawn < stage_right_x_limit)
            {
                //use right
                Instantiate(enemy_type, new Vector3(camera_right_spawn, 2, 0), transform.rotation);
                last_used_right = true;
            }
            else Instantiate(enemy_type, new Vector3(camera_left_spawn, 2, 0), transform.rotation); //use left
        }
        waiting = true;
        yield return new WaitForSeconds(spawn_interval);
        waiting = false;
    }
    
    void Update()
    {
        //spawn enemy every interval
        if (!waiting) StartCoroutine(spawn_enemy());
        
        //every 2 seconds, the spawn interval decreases by 20%
        if (!interval_increase_waiting) StartCoroutine(increase_interval());
    }
}
