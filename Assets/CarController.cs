
using UnityEngine;

public class CarController : MonoBehaviour
{
    public float acceleration = 8f;
    public float maxSpeed = 12f;
    public float steering = 180f;
    public float friction = 2f;

    private float currentSpeed;

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Vertical");

        currentSpeed += moveInput * acceleration * Time.deltaTime;
        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed / 2f, maxSpeed);

        if (moveInput == 0)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, friction * Time.deltaTime);
        }

        float turnInput = Input.GetAxisRaw("Horizontal");

        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            float direction = Mathf.Sign(currentSpeed);

            transform.Rotate(0, 0, -turnInput * steering * direction * Time.deltaTime);
        }

        transform.Translate(Vector2.up * currentSpeed * Time.deltaTime);
    }
}
