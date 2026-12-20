using System;
using System.Collections;
using UnityEngine;

public class money : MonoBehaviour
{
    public float lerp_delay = 1.0f;
    private bool can_move = false;
    public float speed = 0.1f;
    
    IEnumerator delay_lerp_move()
    {
        yield return new WaitForSeconds(lerp_delay);
        can_move = true;
    }

    public void start_delay()
    {
        can_move = false;
        StartCoroutine(delay_lerp_move());
    }
    
    void Update()
    {
        if (can_move)
        {
            //prevent interference from the physics system
            GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, player.instance.transform.position.x, speed),  Mathf.Lerp(transform.position.y, player.instance.transform.position.y, speed), 0);
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            player.instance.increase_money();
            spawner.instance.money_pool.Release(this);
            
            camera.instance.play_money();
        }
    }
}
