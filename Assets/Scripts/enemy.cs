using System;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class enemy : MonoBehaviour
{
    public float speed;
    public float health = 2;
    public float max_scale = 2.0f;
    public float min_scale = 0.5f;
    private float speed_mod = 1.0f;

    //public money money;
    public int money_to_drop = 5;

    void Start()
    {
        //randomise scale
        float random_scale = Random.Range(min_scale, max_scale);
        transform.localScale = new Vector3(random_scale, random_scale, 1);
        speed_mod = max_scale - random_scale + min_scale;

        if (random_scale > 1.2f) health *= 2;
    }
    
    void Update()
    {
        if (player.instance.transform.position.x - transform.position.x > 0) transform.position += new Vector3(speed * speed_mod * Time.deltaTime, 0, 0); //move right
        else transform.position -= new Vector3(speed * speed_mod * Time.deltaTime, 0, 0); //move left
    }

    public void reset_health() {health = 2;}

    //lose health on sword collision
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("sword"))
        {
            ++player.instance.enemies_defeated;
            health -= player.instance.attack;
            if (health <= 0)
            {
                spawner.instance.enemy_pool.Release(this);
                for (int i = 0; i < money_to_drop; ++i)
                {
                    money new_money = spawner.instance.money_pool.Get();
                    new_money.transform.position = transform.position;
                    
                    //add a random force to the rigidbody
                    new_money.GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-1000.0f, 1000.0f), Random.Range(0.0f, 500.0f)));
                    new_money.start_delay();
                }
            }
            else
            {
                //send back
                float knockback = 100.0f;
                if (speed_mod > 1.5f) knockback *= 2.0f;
                if (player.instance.get_facing_dir() == FacingDir.RIGHT) knockback *= -1.0f;
                GetComponent<Rigidbody2D>().AddForce(new Vector3(-knockback, 0, 0));
            }
        }
    }
}