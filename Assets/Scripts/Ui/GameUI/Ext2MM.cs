using UnityEngine;
using UnityEngine.SceneManagement;

public class Ext2MM : MonoBehaviour
{
    public void ExitMainMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
}
