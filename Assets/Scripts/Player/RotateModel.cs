using UnityEngine;
using UnityEngine.InputSystem;

public class RotateModel : MonoBehaviour
{
    private Vector3 moveDir;
    private Animator animator;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        HandleAnimation();
        HandleRotation();
    }

    void HandleRotation()
    {
        float x = 0;
        float z = 0;

        if (Keyboard.current.wKey.isPressed) z += 1;
        if (Keyboard.current.sKey.isPressed) z -= 1;
        if (Keyboard.current.aKey.isPressed) x -= 1;
        if (Keyboard.current.dKey.isPressed) x += 1;

        moveDir = new Vector3(x, 0, z).normalized;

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
