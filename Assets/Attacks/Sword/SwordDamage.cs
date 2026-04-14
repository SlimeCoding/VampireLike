using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    private OrbitingSwordSpawner _parent;

    void Start()
    {
        _parent = GetComponentInParent<OrbitingSwordSpawner>();

    }

    private void OnTriggerEnter(Collider other)
    {
        // Игнорируем самого игрока
        if (other.transform.root == transform.root)
            return;

        if (other.CompareTag("Enemy"))
        {
            EnemyHealth target = other.GetComponent<EnemyHealth>();
            if (target != null)
            {
                target.TakeDamage(_parent.damage);
            }
        }
    }
}
