using UnityEngine;

public class enemy : MonoBehaviour
{
    public float speed;
    
    void Update()
    {
        if (Mathf.Abs(player.instance.transform.position.x - transform.position.x) > 0.0001f)
        {
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, player.instance.transform.position.x, 0.0005f * speed), transform.position.y, transform.position.z);
        }
    }
}
