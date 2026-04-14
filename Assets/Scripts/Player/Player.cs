using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Player : MonoBehaviour
{
    public float PlayerSpeed = 6f;
    public static int Score;
    public static int Difficulty = 1;

    private Vector3 moveDir;
    private Animator animator;
    [SerializeField] private TMP_Text text1;

    void Start()
    {
        // ищем Animator в дочернем объекте
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        text1.text = $"Score: {Score}";
        Control();
        HandleRotation();
        //HandleAnimation();
    }

    void Control()
    {
        if (Keyboard.current.wKey.isPressed) 
        { 
            transform.position += new Vector3(0, 0, PlayerSpeed) * Time.deltaTime; 
        }
        if (Keyboard.current.aKey.isPressed)
        {
            transform.position += new Vector3(-PlayerSpeed, 0, 0) * Time.deltaTime;
        }
        if (Keyboard.current.sKey.isPressed) 
        { 
            transform.position += new Vector3(0, 0, -PlayerSpeed) * Time.deltaTime; 
        }
        if (Keyboard.current.dKey.isPressed) 
        { 
            transform.position += new Vector3(PlayerSpeed, 0, 0) * Time.deltaTime; 
        }
    }

    void HandleRotation()
    {

        if (moveDir != Vector3.zero)
        {
            transform.forward = moveDir;
        }
    }

    void HandleAnimation()
    {
        bool isMoving = moveDir != Vector3.zero;
        animator.SetBool("isMoving", isMoving);
    }

}