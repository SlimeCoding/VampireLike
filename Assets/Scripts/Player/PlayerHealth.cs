using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("HP")]
    public float maxHP = 100;
    public float currentHP;
    [Header("Regeneration")]
    public float regen = 3;
    public float RegenDelay = 1;
    private float RDR = 1;

    public DeathMenu deathMenu;

    void Start()
    {
        currentHP = maxHP;
        RDR = RegenDelay;
    }
    void Update()
    {
        if(currentHP > 0 && currentHP < maxHP)
        {
            regeneration();
        }
        
    }

    public void TakeDamage(int Edamage)
    {
        currentHP -= Edamage;

        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }

        Debug.Log("HP: " + currentHP);
    }

    void Die()
    {
        Debug.Log("Player died");
        deathMenu.ShowMenu();
    }
    
    void regeneration()
    {
        RegenDelay -= 1;
        if(RegenDelay == 0)
        {
            currentHP += regen * Time.deltaTime * 0.05f;
            RegenDelay = RDR;
        }
        if (currentHP > maxHP)
            currentHP = maxHP;

    }
}