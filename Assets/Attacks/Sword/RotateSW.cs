using UnityEngine;

public class RotateSW : MonoBehaviour
{
    public float Speeds = 80;

    void Update()
    {
        transform.Rotate(Vector3.up * Speeds * Time.deltaTime);
    }
}
