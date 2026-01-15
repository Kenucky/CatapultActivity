using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) 
        {
            EnemyController enemy = collision.gameObject.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.OnProjectileHit();
            }
            Destroy(gameObject);
        }
    }
}