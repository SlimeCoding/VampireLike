using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    public PlayerHealth player;
    public Image healthImage;

    void Update()
    {
        float fill = (float)player.currentHP / player.maxHP;
        healthImage.fillAmount = fill;

    }
}