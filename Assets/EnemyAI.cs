using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 5f;
    public float hitPower = 7f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;

        direction.y = 0;

        if (direction.magnitude > 1f)
        {
            rb.AddForce(direction.normalized * moveSpeed, ForceMode.Force);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();

            if (playerRb != null)
            {
                Vector3 direction = collision.transform.position - transform.position;
                direction.y = 0;

                playerRb.AddForce(direction.normalized * hitPower, ForceMode.Impulse);
            }
        }
    }
}