using UnityEngine;
using TMPro;

public class LvlText : MonoBehaviour
{
    [SerializeField] private TMP_Text text1;

    void Update()
    {
        text1.text = $"Lvl: {PlayerXP.level}";
    }
}
