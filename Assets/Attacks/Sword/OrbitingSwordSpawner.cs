using UnityEngine;

public class OrbitingSwordSpawner : MonoBehaviour
{
    [Header("Attack toggle")]
    public bool hasAttack = true;

    [Header("Sword settings")]
    public int damage = 10;
    public GameObject swordPrefab;
    public int swordCount = 1;
    public float radius = 1.5f;
    public int bstFve = 1;


    [Header("Rotation")]
    public float rotationSpeed = 180f;

    private GameObject[] swords;
    private int lastSwordCount;

    void Start()
    {
        if (hasAttack)
            SpawnSwords();

        lastSwordCount = swordCount;
    }

    void Update()
    {

        // вращение вокруг оси Y
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);

        if (hasAttack && swordCount != lastSwordCount)
        {
            SpawnSwords();
            lastSwordCount = swordCount;
        }
    }

    public void SpawnSwords()
    {
        if (swords != null)
        {
            for (int i = 0; i < swords.Length; i++)
            {
                if (swords[i] != null)
                    Destroy(swords[i]);
            }
        }

        swords = new GameObject[swordCount];

        for (int i = 0; i < swordCount; i++)
        {
            float angle = i * Mathf.PI * 2f / swordCount;

            Vector3 position = new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius
            );

            // направление от игрока
            Vector3 direction = position.normalized;

            // поворот "лучом" от центра
            Quaternion rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);

            swords[i] = Instantiate(
                swordPrefab,
                transform.position + position,
                rotation,
                transform
            );
        }
    }

    public void lvlup(int lvl)
    {
        damage = damage + 5;
        bstFve += lvl;
        if (bstFve == 5)
        {
            swordCount += 1;
        }
    }
}