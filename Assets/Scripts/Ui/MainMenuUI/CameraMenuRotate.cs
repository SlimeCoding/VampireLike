using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMenuRotate : MonoBehaviour
{
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0, 50f, 0); // Скорость вращения по осям

    void Update()
    {
        // Вращаем объект вокруг его собственной оси (Space.Self) или мировой (Space.World)
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
