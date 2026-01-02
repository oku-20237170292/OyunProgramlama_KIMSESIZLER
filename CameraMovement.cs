using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public float scrollSpeed = 2f;
    private float baseScrollSpeed;
    private float speedMultiplier = 1f;

    void Start()
    {
        baseScrollSpeed = scrollSpeed;
    }

    void Update()
    {
        float currentSpeed = baseScrollSpeed * speedMultiplier;
        transform.Translate(Vector3.right * currentSpeed * Time.deltaTime);
    }
    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
    }
}