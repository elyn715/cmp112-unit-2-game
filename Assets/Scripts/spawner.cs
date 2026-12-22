using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class spawner : MonoBehaviour
{
    public static spawner instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }
    
    //enemy 1 spawn intervals
    public float starting_spawn_interval = 2.0f;
    [SerializeField] private float spawn_interval = 2.0f;
    private bool waiting = false;
    private bool interval_increase_waiting = true;
    public float interval_increase_rate = 2.0f;
    private int times_decreased = 0;

    //enemy 2 and 3 spawn intervals - fixed
    public float enemy2_spawn_interval = 4.0f;
    public float enemy3_spawn_interval = 9.0f;
    [SerializeField] private bool enemy2_waiting = false;
    [SerializeField] private bool enemy3_waiting = false;

    //stage limits
    public float stage_left_x_limit = 0.0f;
    public float stage_right_x_limit = 0.0f;
    private bool last_used_right = false;
    
    //types
    public enemy enemy_type;
    public enemy enemy2_type;
    public enemy enemy3_type;
    public money money_type;

    //enemy 2 and 3 are not spawned as often, so they will be instantiated normally
    [NonSerialized] public IObjectPool<enemy> enemy_pool;
    [NonSerialized] public IObjectPool<money> money_pool;
    
    //check spawn position is within stage limits
    private Vector3 validate_spawn_position(Vector3 position)
    {
        //fix to stage limits
        if (position.x < stage_left_x_limit) position.x = stage_left_x_limit;
        if (position.x > stage_right_x_limit) position.x = stage_right_x_limit;
        return position;
    }
    
    IEnumerator spawn_enemy2()
    {
        enemy2_waiting = true;
        
        //wait
        yield return new WaitForSeconds(enemy2_spawn_interval);
        
        //spawn enemy a random distance from the player x
        Instantiate(enemy2_type, validate_spawn_position(new Vector3(player.instance.transform.position.x + Random.Range(-1.0f, 1.0f),
                player.instance.transform.position.y + camera.instance.GetComponent<Camera>().orthographicSize, 0.0f)), transform.rotation);
        enemy2_waiting = false;
    }

    IEnumerator spawn_enemy3()
    {
        enemy3_waiting = true;
        
        //wait
        yield return new WaitForSeconds(enemy3_spawn_interval);
        
        //spawn enemy a random distance from player x
        Instantiate(enemy3_type, validate_spawn_position(new Vector3(player.instance.transform.position.x + Random.Range(-3.0f, 3.0f), -10.0f, 0.0f)), transform.rotation);
        enemy3_waiting = false;
    }

    //for enemy 1 spawn interval - interval decreases over time
    private IEnumerator decrease_interval()
    {
        interval_increase_waiting = true;
        
        //wait
        yield return new WaitForSeconds(interval_increase_rate);
        
        //decrease interval
        ++times_decreased;
        spawn_interval *= 0.8f;
        interval_increase_waiting = false;
    }
    
    //reset for next run
    public void reset()
    {
        //reset intervals
        spawn_interval = starting_spawn_interval;
        waiting = false;
        enemy2_waiting = false;
        enemy3_waiting = false;
        last_used_right = false;
        interval_increase_waiting = true;
        
        //return and clear all enemy 1
        foreach (enemy e in FindObjectsByType<enemy>())
        {
            if(e.gameObject.activeSelf && e.type == EnemyType.NORMAL) enemy_pool.Release(e);
        }
        enemy_pool.Clear();
        
        //return and clear all money
        foreach (money m in FindObjectsByType<money>())
        {
            if(m.gameObject.activeSelf) money_pool.Release(m);
        }
        money_pool.Clear();
        
        //reset bullets
        foreach (bullet b in FindObjectsByType<bullet>())
        {
            Destroy(b.gameObject);
        }
        
        //remove all enemy 2 and 3
        foreach (enemy enemy in FindObjectsByType<enemy>())
        {
            if (enemy.type != EnemyType.NORMAL) Destroy(enemy.gameObject);
        }
        
        //stop timers
        StopAllCoroutines();
        
        //start next enemy1 timer
        StartCoroutine(decrease_interval());
    }

    //alternate between spawning to the left and right of the camera when possible
    Vector3 get_spawn_position()
    {
        //calculate left and right spawn
        float camera_left_spawn = camera.instance.transform.position.x - camera.instance.world_width - 1.0f;
        float spawn_to_use = camera.instance.transform.position.x + camera.instance.world_width + 1.0f; //right spawn by default
        
        if (last_used_right)
        {
            //try to use left
            if (camera_left_spawn > stage_left_x_limit) //use left
            {
                spawn_to_use = camera_left_spawn;
                last_used_right = false;
            }
        }
        else
        {
            //try to yse right
            if (spawn_to_use < stage_right_x_limit) last_used_right = true; //use right
            else spawn_to_use = camera_left_spawn; //use left
        }
        return new Vector3(spawn_to_use, 2, 0);
    }
    
    void Start()
    {
        //set interval
        spawn_interval = starting_spawn_interval;

        //setup object pools
        enemy_pool = new ObjectPool<enemy>(() =>
        {
            //create
            return Instantiate(enemy_type);
        }, enemy =>
        {
            //reset previously instantiated enemy
            enemy.gameObject.SetActive(true);
            enemy.reset(enemy_type.health);
            enemy.transform.position = get_spawn_position();
        }, enemy =>
        {
            //deactivate enemy
            enemy.gameObject.SetActive(false);
        }, enemy =>
        {
            //destroy enemy
            if(enemy) Destroy(enemy.gameObject);
        }, false,  10, 30);
        //money pool
        money_pool = new ObjectPool<money>(() =>
        {
            //create
            return Instantiate(money_type);
        }, money =>
        {
            //activate
            money.gameObject.SetActive(true);
        }, money =>
        {
            //deactivate
            money.gameObject.SetActive(false);
        }, money =>
        {
            //destroy
            if(money) Destroy(money.gameObject);
        }, false,  10, 10);
        
        //start enemy 1 timer
        StartCoroutine(decrease_interval());
    }
    
    //spawn enemy 1
    IEnumerator spawn_enemy()
    {
        //get enemy from pool
        enemy new_enemy = enemy_pool.Get();
        
        //get stronger every 4 increases
        if (times_decreased % 4 == 0 && times_decreased != 0) new_enemy.health *= 2;
        
        //wait
        waiting = true;
        yield return new WaitForSeconds(spawn_interval);
        waiting = false;
    }
    
    void Update()
    {
        //spawn enemies
        if (!waiting) StartCoroutine(spawn_enemy());
        if (!enemy2_waiting) StartCoroutine(spawn_enemy2());
        if (!enemy3_waiting) StartCoroutine(spawn_enemy3());
        
        //decrease enemy 1 interval
        if (!interval_increase_waiting) StartCoroutine(decrease_interval());
    }
}
