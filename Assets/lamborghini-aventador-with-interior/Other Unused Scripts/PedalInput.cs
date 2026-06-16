using UnityEngine;
using UnityEngine.InputSystem;

public class PedalInput : MonoBehaviour
{
    public InputActionProperty accelerate;
    public InputActionProperty brake;

    [Range(0,1)] public float accelValue;
    [Range(0,1)] public float brakeValue;

    void OnEnable()
    {
        accelerate.action.Enable();
        brake.action.Enable();
    }

    void OnDisable()
    {
        accelerate.action.Disable();
        brake.action.Disable();
    }

    void Update()
    {
        accelValue = accelerate.action.ReadValue<float>();
        brakeValue = brake.action.ReadValue<float>();
    }
}