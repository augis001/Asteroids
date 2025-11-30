using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boulder : MonoBehaviour
{
    // Adjustable speed in the Inspector
    public float movementSpeed = 2.0f;

    private Transform player;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player != null)
        {
            Vector2 direction = (player.position - transform.position).normalized;

            rb.velocity = direction * movementSpeed;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Pralaimejai");
            Destroy(other.gameObject);

        }

        else if (other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);

            Debug.Log("Nusovei akmeni");
            Destroy(gameObject);
        }
    }
}
