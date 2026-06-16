using UnityEngine;

public class ArcadeCarVRComplete : MonoBehaviour
{
    [Header("Steering")]
    public float maxSteerAngle = 35f;
    public float turnSpeed = 45f;

    [Header("Speed Settings")]
    public float maxSpeed = 30f;
    public float reverseSpeed = 6f;

    [Header("Acceleration")]
    public float acceleration = 10f;
    public float deceleration = 6f;

    [Header("Drag")]
    public float airResistance = 0.015f;

    private float speed = 0f;
    private float targetSpeed = 0f;
    private float currentSteerAngle = 0f;
    private float externalThrottle = 0f;
    private float externalBrake = 0f;

    void Update()
    {
        HandleInput();
        HandleMovement();
    }

    void HandleInput()
    {
        float input = externalThrottle - externalBrake;

        if (input > 0)
            targetSpeed = maxSpeed * input;
        else if (input < 0)
            targetSpeed = reverseSpeed * input;
        else
            targetSpeed = 0;
    }

    void HandleMovement()
    {
        speed = Mathf.MoveTowards(speed, targetSpeed, acceleration * Time.deltaTime);

        if (Mathf.Approximately(targetSpeed, 0))
            speed = Mathf.MoveTowards(speed, 0, deceleration * Time.deltaTime);

        float resistance = speed * speed * airResistance;
        speed -= Mathf.Sign(speed) * resistance * Time.deltaTime;

        transform.position += transform.forward * speed * Time.deltaTime;

        if (Mathf.Abs(speed) > 0.1f)
        {
            float speedFactor = Mathf.Clamp01(Mathf.Abs(speed) / maxSpeed);
            speedFactor = Mathf.Lerp(0.8f, 0.25f, speedFactor);

            float steerNormalized = currentSteerAngle / maxSteerAngle;
            steerNormalized = Mathf.Sign(steerNormalized) * steerNormalized * steerNormalized;

            float turn = steerNormalized * turnSpeed * speedFactor;
            transform.Rotate(Vector3.up, turn * Time.deltaTime);
        }
    }

    public void SetSteeringAngle(float angle)
    {
        currentSteerAngle = Mathf.Clamp(angle, -maxSteerAngle, maxSteerAngle);
    }

    public void SetThrottle(float value)
    {
        externalThrottle = value;
    }

    public void SetBrake(float value)
    {
        externalBrake = value;
    }
}