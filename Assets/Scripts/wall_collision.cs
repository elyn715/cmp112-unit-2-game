using UnityEngine;

public class wall_collision : MonoBehaviour
{
    //stop sword if collision
    void OnTriggerEnter2D(Collider2D collision)
    {
        //stop attack
        if (collision.CompareTag("sword")) player.instance.sword.cancel_attack();
    }
}
