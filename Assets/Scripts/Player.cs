using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float nzn = 0.1f;
    public float maxGreitis = 1;
    public float greitis = 0.9f;
    public Transform muzzle;
    public GameObject bullet;
    private Rigidbody2D rb;
    public AudioSource shootSound;
    public float xSiena = 2.8f;
    public float ySiena = 2.8f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            rb.AddForce(transform.right * nzn);
        }
        if(rb.velocity.magnitude > maxGreitis)
        {
            nzn = 0;
            rb.velocity = rb.velocity.normalized * greitis;
        }
        else
        {
            nzn = 0.1f;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mousePos - transform.position;

        float kampas = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, kampas);

        Sienos();
    }

    void Sienos()
    {
        Vector2 Pos = transform.position;

        if (Pos.x > xSiena)
        {
            Pos.x = xSiena;
        }
        if (Pos.x < -xSiena)
        {
            Pos.x = -xSiena;
        }

        if (Pos.y > ySiena)
        {
            Pos.y = ySiena;
        }
        if (Pos.y < -ySiena)
        {
            Pos.y = -ySiena;
        }

        transform.position = Pos;
    }

    void Shoot()
    {
        shootSound.PlayOneShot(shootSound.clip);
        Instantiate(bullet, muzzle.position, muzzle.rotation);
        shootSound.PlayOneShot(shootSound.clip);

    }
}
