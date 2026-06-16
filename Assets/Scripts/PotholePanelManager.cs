using UnityEngine;

public class PotholePanelManager : MonoBehaviour
{
    [SerializeField] public GameObject lowSeverityPanel;
    [SerializeField] public GameObject mediumSeverityPanel;
    [SerializeField] public GameObject highSeverityPanel;

    void Start()
    {
        HideAll();
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Trigger_Zone1"))
        {
            lowSeverityPanel.SetActive(true);
        }
        else if(other.CompareTag("Trigger_Zone2"))
        {
            mediumSeverityPanel.SetActive(true);
        }
        else if(other.CompareTag("Trigger_Zone3"))
        {
            highSeverityPanel.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        HideAll();
    }

    private void HideAll()
    {
        lowSeverityPanel.SetActive(false);
        mediumSeverityPanel.SetActive(false);
        highSeverityPanel.SetActive(false);
    }
}
