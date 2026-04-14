using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 5;
    public float attackCooldown = 1f;

    private float lastAttackTime;

    void Update()
    {
        if(Timer.GlobalTimeSec == 60)
        {
            damage += 1 * Player.Difficulty;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time - lastAttackTime >= attackCooldown)
            {
                PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();
                if (player != null)
                {
                    player.TakeDamage(damage);
                    lastAttackTime = Time.time;
                }
            }
        }
    }
}
