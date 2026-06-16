using UnityEngine;

public class CarStabilizer : MonoBehaviour
{
    private Rigidbody rb;
    // Set Y to -1.0 to pull the weight below the axles
    public Vector3 lowCenterOfMass = new Vector3(0, -1.0f, 0.5f); 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = lowCenterOfMass;
        
        // Use Interpolate to keep physics smooth during rotations
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        
        // Ensure the mass is high enough (1500kg) to resist small part jitter
        rb.mass = 1500f;
    }
}