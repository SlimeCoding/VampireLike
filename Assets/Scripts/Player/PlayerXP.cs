using UnityEngine;

public class PlayerXP : MonoBehaviour
{
    public static int level = 1;
    public int currentXP = 0;

    public int baseXP = 50;

    public int GetRequiredXP()
    {
        return baseXP + 5 * level;
    }

    public void AddXP(int amount)
    {
        currentXP += amount;

        if (currentXP >= GetRequiredXP())
        {
            currentXP = 0;
            level++;
            Player.Score += level * 5;
            Debug.Log("Level Up! " + level);
            baseXP = baseXP + 5 * level;
            FindObjectOfType<OrbitingSwordSpawner>().lvlup(1);
        }
    }
}
