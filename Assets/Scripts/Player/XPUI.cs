using UnityEngine;
using UnityEngine.UI;

public class XPUI : MonoBehaviour
{
    public PlayerXP playerXP;
    public Image xpBar;

    void Update()
    {
        float fill = (float)playerXP.currentXP / playerXP.GetRequiredXP();
        xpBar.fillAmount = fill;
    }
}