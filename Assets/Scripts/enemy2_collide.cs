using UnityEngine;

public class enemy2_collide : MonoBehaviour
{
    //lose health on sword collision
    private void OnTriggerEnter2D(Collider2D collision)
    {
        gameObject.SetActive(false);
    }
}
