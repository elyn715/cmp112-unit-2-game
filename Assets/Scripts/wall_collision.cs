using UnityEngine;

public class wall_collision : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        //stop attack if sword collides with wall
        if (collision.CompareTag("sword")) player.instance.sword.cancel_attack();
    }
}
