using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class Steering : MonoBehaviour
{
    [Header("Steering Wheel")]
    public Transform m_offset;
    public Transform m_SteeringWheel;
    public Transform m_SteeringWheelChild;

    [Header("Car Settings")]
    public float m_maxSteerAngle = 35f;

    [Header("Car Controller")]
    public ArcadeCarVRComplete m_carController;

    private Transform m_target;
    private Vector3 m_fromVector;
    private bool m_steered;
    private float m_angleBetween;
    private float m_currentSteerAngle = 0f;

    private float GetLeftTrigger()
    {
        var devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
        if (devices.Count > 0)
        {
            devices[0].TryGetFeatureValue(CommonUsages.trigger, out float value);
            return value;
        }
        return 0f;
    }

    private float GetRightTrigger()
    {
        var devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count > 0)
        {
            devices[0].TryGetFeatureValue(CommonUsages.trigger, out float value);
            return value;
        }
        return 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            m_target = other.transform;

            m_offset.position = m_target.position;
            m_offset.localPosition = new Vector3(m_offset.localPosition.x, 0, m_offset.localPosition.z);
            Vector3 dir = m_offset.position - transform.position;

            Quaternion rot = Quaternion.LookRotation(dir, transform.up);

            m_SteeringWheelChild.SetParent(null);
            m_SteeringWheel.rotation = rot;
            m_SteeringWheelChild.SetParent(m_SteeringWheel);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player")
            m_target = other.transform;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            m_target = null;
            m_steered = false;
        }
    }

    private void Update()
    {
        if (m_target)
        {
            m_offset.position = m_target.position;
            m_offset.localPosition = new Vector3(m_offset.localPosition.x, 0, m_offset.localPosition.z);
            Vector3 dir = m_offset.position - transform.position;

            Quaternion rot = Quaternion.LookRotation(dir, transform.up);
            m_SteeringWheel.rotation = rot;

            if (m_steered)
            {
                m_angleBetween = Vector3.Angle(m_fromVector, dir);
                Vector3 cross = Vector3.Cross(m_fromVector, dir);
                if (cross.y < 0)
                    m_angleBetween = -m_angleBetween;

                m_fromVector = dir;

                m_currentSteerAngle += m_angleBetween / 10;
                m_currentSteerAngle = Mathf.Clamp(m_currentSteerAngle, -m_maxSteerAngle, m_maxSteerAngle);

                if (m_carController != null)
                    m_carController.SetSteeringAngle(m_currentSteerAngle);
            }
            else
            {
                m_steered = true;
                m_fromVector = dir;
            }
        }

        float leftTrigger = GetLeftTrigger();
        float rightTrigger = GetRightTrigger();

        if (m_carController != null)
        {
            m_carController.SetThrottle(rightTrigger);
            m_carController.SetBrake(leftTrigger);
        }
        else
        {
            Debug.LogWarning("Car Controller is not assigned in Steering script!");
        }
    }
}
