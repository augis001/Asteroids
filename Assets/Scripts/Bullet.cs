using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Invoke("destroy", 2);
    }

    void Update()
    {
        rb.velocity = transform.right * 10;
    }

    private void destroy()
    {
        Destroy(gameObject);
    }
}
