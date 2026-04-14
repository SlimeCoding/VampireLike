using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public float health = 25;

    private Renderer rend;
    private Color originalColor;

    private void Start()
    {
        rend = GetComponentInChildren<Renderer>();
        originalColor = rend.material.color;
    }

    void Update()
    {
        if (Timer.GlobalTimeSec == 60)
        {
            health += 5 * Player.Difficulty;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        StartCoroutine(DamageFlash());

        if (health <= 0)
        {
            Destroy(gameObject);
            FindObjectOfType<PlayerXP>().AddXP(10);
            Player.Score += 3;
        }
    }

    IEnumerator DamageFlash()
    {
        rend.material.color = Color.red;
        yield return new WaitForSeconds(0.35f);
        rend.material.color = originalColor;
    }
}
