using UnityEngine;

public class PedalReader : MonoBehaviour
{
    public HingeJoint hinge;
    public float maxAngle = 30f;

    public float value;

    void Update()
    {
        float angle = hinge.angle;
        value = Mathf.Clamp01(Mathf.Abs(angle) / maxAngle);
    }
}
