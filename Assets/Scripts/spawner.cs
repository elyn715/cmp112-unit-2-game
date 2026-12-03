using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class spawner : MonoBehaviour
{
    [SerializeField] public List<Vector3> spawn_points;
    //spawn a new enemy every second
    public float spawn_interval = 1.0f;
    private Vector3 default_spawn = new Vector3(0, 2, 0);
    private bool waiting = false;
    private int list_index = 0;
    
    public enemy enemy_type;

    IEnumerator spawn_enemy()
    {
        if (spawn_points.Count > 0)
        {
            Instantiate(enemy_type, spawn_points[list_index], transform.rotation);
            if(list_index + 1 < spawn_points.Count) ++list_index;
            else list_index = 0;
        }
        else Instantiate(enemy_type, default_spawn, transform.rotation);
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
