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
        else
        {
            Destroy(gameObject);
        }
    }
    
    //spawn a new enemy every second
    public float starting_spawn_interval = 2.0f;
    [SerializeField] private float spawn_interval = 2.0f;
    private bool waiting = false;

    public float enemy2_spawn_interval = 4.0f;
    public float enemy3_spawn_interval = 9.0f;
    [SerializeField] private bool enemy2_waiting = false;
    [SerializeField] private bool enemy3_waiting = false;

    public float stage_left_x_limit = 0.0f;
    public float stage_right_x_limit = 0.0f;
    private bool last_used_right = false;
    
    public enemy enemy_type;
    public enemy enemy2_type;
    public enemy enemy3_type;
    public money money_type;

    //enemy 2 and 3 are not spawned as often, so they will be instantiated normally.
    [NonSerialized] public IObjectPool<enemy> enemy_pool;
    [NonSerialized] public IObjectPool<money> money_pool;
    
    private bool interval_increase_waiting = true;
    public float interval_increase_rate = 2.0f;
    private int times_increased = 0;

    private Vector3 validate_spawn_position(Vector3 position)
    {
        if (position.x < stage_left_x_limit) position.x = stage_left_x_limit;
        if (position.x > stage_right_x_limit) position.x = stage_right_x_limit;
        return position;
    }
    
    IEnumerator spawn_enemy2()
    {
        enemy2_waiting = true;
        yield return new WaitForSeconds(enemy2_spawn_interval);
        Instantiate(enemy2_type, validate_spawn_position(new Vector3(player.instance.transform.position.x + Random.Range(-1.0f, 1.0f),
                player.instance.transform.position.y + camera.instance.GetComponent<Camera>().orthographicSize, 0.0f)), transform.rotation);
        enemy2_waiting = false;
    }

    IEnumerator spawn_enemy3()
    {
        enemy3_waiting = true;
        yield return new WaitForSeconds(enemy3_spawn_interval);
        Instantiate(enemy3_type, validate_spawn_position(new Vector3(player.instance.transform.position.x + Random.Range(-3.0f, 3.0f), -10.0f, 0.0f)), transform.rotation);
        enemy3_waiting = false;
    }

    private IEnumerator decrease_interval()
    {
        interval_increase_waiting = true;
        yield return new WaitForSeconds(interval_increase_rate);
        ++times_increased;
        spawn_interval *= 0.8f;
        interval_increase_waiting = false;
    }
    
    public void reset()
    {
        spawn_interval = starting_spawn_interval;
        waiting = false;
        enemy2_waiting = false;
        enemy3_waiting = false;
        last_used_right = false;
        interval_increase_waiting = true;
        
        Debug.Log("before enemy pool reset");
        foreach (enemy e in FindObjectsByType<enemy>())
        {
            if(e.gameObject.activeSelf && e.type == EnemyType.NORMAL) enemy_pool.Release(e);
        }
        enemy_pool.Clear();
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
            if (enemy.type != EnemyType.NORMAL)
            {
                Destroy(enemy.gameObject);
            }
        }
        
        StopAllCoroutines();
        
        StartCoroutine(decrease_interval());
    }

    Vector3 get_spawn_position()
    {
        float camera_left_spawn = camera.instance.transform.position.x - camera.instance.world_width - 1.0f;
        float spawn_to_use = camera.instance.transform.position.x + camera.instance.world_width + 1.0f; //right spawn by default
        
        if (last_used_right)
        {
            if (camera_left_spawn > stage_left_x_limit) //use left
            {
                spawn_to_use = camera_left_spawn;
                last_used_right = false;
            }
        }
        else
        {
            if (spawn_to_use < stage_right_x_limit) last_used_right = true; //use right
            else spawn_to_use = camera_left_spawn; //use left
        }
        return new Vector3(spawn_to_use, 2, 0);
    }
    
    void Start()
    {
        spawn_interval = starting_spawn_interval;
        
        enemy_pool = new ObjectPool<enemy>(() =>
        {
            return Instantiate(enemy_type);
        }, enemy =>
        {
            enemy.gameObject.SetActive(true);
            enemy.reset(enemy_type.health);

            enemy.transform.position = get_spawn_position();

        }, enemy =>
        {
            enemy.gameObject.SetActive(false);
        }, enemy =>
        {
            if(enemy) Destroy(enemy.gameObject);
        }, false,  10, 30);
        
        money_pool = new ObjectPool<money>(() =>
        {
            return Instantiate(money_type);
        }, money =>
        {
            money.gameObject.SetActive(true);
        }, money =>
        {
            money.gameObject.SetActive(false);
        }, money =>
        {
            if(money) Destroy(money.gameObject);
        }, false,  10, 10);
        
        StartCoroutine(decrease_interval());
    }
    
    IEnumerator spawn_enemy()
    {
        enemy new_enemy = enemy_pool.Get();
        //get stronger every 4 increases
        if (times_increased % 4 == 0 && times_increased != 0)
        {
            new_enemy.health *= 2;
        }
        
        waiting = true;
        yield return new WaitForSeconds(spawn_interval);
        waiting = false;
    }
    
    void Update()
    {
        //spawn enemy every interval
        if (!waiting) StartCoroutine(spawn_enemy());

        if (!enemy2_waiting) StartCoroutine(spawn_enemy2());

        if (!enemy3_waiting) StartCoroutine(spawn_enemy3());
        
        //every 2 seconds, the spawn interval decreases by 20%
        if (!interval_increase_waiting) StartCoroutine(decrease_interval());
    }
}
