using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;  // Constant velocity (Newton's First Law: inertia)
    public Transform target;      // The catapult base

    [Header("Stun/Floating State")]
    private bool isStunned = false;
    private float stunDuration = 3f;
    private float stunTimer = 0f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (target == null)
        {
            target = GameObject.Find("CatapultHitBox").transform;
        }
    }

    void Update()
    {
        if (!isStunned)
        {
            // Move towards target at constant speed (inertia)
            Vector3 direction = (target.position - transform.position).normalized;
            rb.velocity = direction * moveSpeed; 
        }
        else
        {
            rb.AddForce(Vector3.up * 5f, ForceMode.Acceleration);  // Upward acceleration (Newton's Second Law)
            rb.useGravity = false; 
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0)
            {
                isStunned = false;
                rb.useGravity = true;  
                rb.velocity = Vector3.zero;  
            }
        }
    }

    public void OnProjectileHit()
    {
        isStunned = true;
        stunTimer = stunDuration;
        GetComponent<Renderer>().material.color = Color.yellow;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "CatapultHitBox")
        {
            Debug.Log("Game Over! Enemy hit the catapult.");
            Time.timeScale = 0;  
        }
    }
}