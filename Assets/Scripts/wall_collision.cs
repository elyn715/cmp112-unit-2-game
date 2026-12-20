using UnityEngine;

public class wall_collision : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("sword"))
        {
            player.instance.sword.cancel_attack();
            Debug.Log("attack canceled");
        }
    }
}
