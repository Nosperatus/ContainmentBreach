using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    private float speed = 15f;
    private float speedFactor;
    Vector2 targetPosition;


    // Update is called once per frame
    void Start()
    {
        targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        speedFactor = speed * Time.deltaTime;
    }

    void Update()
    {
        //Move projectile towards the target position(Mouse position)
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speedFactor);

        //If projectile has reached target destination, destroy projectile
        if ((transform.position.x == targetPosition.x) && (transform.position.y == targetPosition.y))
        {
            Destroy(gameObject);
        }
    }

    //Prevent projectiles from deleting eachother on collision
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag != "Bullet")
        {
            Destroy(gameObject);
        }

    }

    //Destroy projectile when colliding with a wall
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Wall")
        {
            Destroy(gameObject);
        }
    }
}
