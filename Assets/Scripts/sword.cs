using System;
using UnityEngine;

public class sword : MonoBehaviour
{
    public float start_angle = 0.0f;
    public float end_angle = 180.0f;
    public float speed = 1.0f;
    private bool attacking = false;
    private FacingDir dir = FacingDir.RIGHT;
    private SpriteRenderer sprite;
    
    void OnAttack()
    {
        if (!attacking)
        {
            attacking = true;
            sprite.enabled = true;
            GetComponentInChildren<BoxCollider2D>().enabled = true;
            
            switch (dir)
            {
                //use positive
                case FacingDir.LEFT: transform.eulerAngles = new Vector3(0, 0, start_angle); break;
                //use negative
                case FacingDir.RIGHT: transform.eulerAngles = new Vector3(0, 0, -start_angle); break;
            }
        }
    }
    
    void Start()
    {
        foreach (SpriteRenderer s in GetComponentsInChildren<SpriteRenderer>()) 
            if (s.name == "sword_sprite") sprite = s;
        sprite.enabled = false;
        GetComponentInChildren<BoxCollider2D>().enabled = false;
        
        dir = GetComponentInParent<player>().get_facing_dir();
        
        if(dir == FacingDir.LEFT) transform.eulerAngles = new Vector3(0, 0, start_angle);
        else transform.eulerAngles = new Vector3(0, 0, -start_angle);
    }

    private void FixedUpdate()
    {
        if (attacking)
        {
            switch (dir)
            {
                case FacingDir.LEFT:
                    transform.eulerAngles += new Vector3(0, 0, speed);
                    if (transform.eulerAngles.z > end_angle)
                    {
                        attacking = false;
                        sprite.enabled = false;
                        GetComponentInChildren<BoxCollider2D>().enabled = false;
                    }
                    break;
                case FacingDir.RIGHT:
                    transform.eulerAngles -= new Vector3(0, 0, speed);
                    if (360 - transform.eulerAngles.z > end_angle)
                    {
                        attacking = false; 
                        sprite.enabled = false;
                        GetComponentInChildren<BoxCollider2D>().enabled = false;
                    }
                    break;
            }
        }
        else
        {
            dir = GetComponentInParent<player>().get_facing_dir();
        }
    }
}

