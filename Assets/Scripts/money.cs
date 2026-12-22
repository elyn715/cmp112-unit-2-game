using System;
using System.Collections;
using UnityEngine;

public class money : MonoBehaviour
{
    //movement
    public float speed = 0.1f;
    public float lerp_delay = 1.0f;
    private bool can_move = false;
    
    //wait before moving to player
    IEnumerator delay_lerp_move()
    {
        //wait
        yield return new WaitForSeconds(lerp_delay);
        can_move = true;
    }

    //start waiting
    public void start_delay()
    {
        can_move = false;
        StartCoroutine(delay_lerp_move());
    }
    
    void Update()
    {
        if (can_move)
        {
            //prevent interference from the physics system, move towards player
            GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, player.instance.transform.position.x, speed),  Mathf.Lerp(transform.position.y, player.instance.transform.position.y, speed), 0);
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            //give player the money, update ui
            ++player.instance.money;
            in_game_ui.instance.update_money_potions();
            
            //delete
            spawner.instance.money_pool.Release(this);
            
            //play sound
            camera.instance.play_money();
        }
    }
}
