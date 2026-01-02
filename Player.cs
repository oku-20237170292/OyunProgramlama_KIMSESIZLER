using UnityEngine;

public class Player_0 : MonoBehaviour
{
    public float verticalSpeed = 5f; 
    public float minY = -4f;
    public float maxY = 4f;
    
    private float baseVerticalSpeed;
    private float speedMultiplier = 1f;

    void Start()
    {
        baseVerticalSpeed = verticalSpeed;
    }

    void Update()
    {
        float verticalInput = Input.GetAxis("Vertical");
        float currentSpeed = baseVerticalSpeed * speedMultiplier;
        float movementY = verticalInput * currentSpeed * Time.deltaTime;
        float newY = transform.position.y + movementY;
        newY = Mathf.Clamp(newY, minY, maxY);
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
    }
}