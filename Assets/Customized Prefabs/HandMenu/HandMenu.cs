using FishNet.Object;
using MixedReality.Toolkit.SpatialManipulation;
using MixedReality.Toolkit.UX;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] GameObject settingsPanel;
    [SerializeField] GameObject AdminPanel;
    [SerializeField] GameObject TimetablePanel;

    HandConstraintPalmUp handConstraintPalmUp;

    private void Start()
    {
        handConstraintPalmUp = GetComponent<HandConstraintPalmUp>();
    }

    private void Update()
    {
    }

    public void SettingsPanelActivation(bool hardOff)
    {
        if(!hardOff)
        {
            settingsPanel.SetActive(!settingsPanel.activeSelf);
        }
        else
        {
            settingsPanel.SetActive(false);
        }

        if(handConstraintPalmUp.Handedness == MixedReality.Toolkit.Handedness.Left)
        {
            settingsPanel.transform.localPosition = new Vector3(0.08f, 0, 0);
        }
        else
        {
            settingsPanel.transform.localPosition = new Vector3(-0.08f, 0, 0);
        }
    }


    public void AdminPanelActivation()
    {
        AdminPanel.SetActive(true);
    }

    public void TimetablePanelActivation() 
    {
        TimetablePanel.SetActive(true);
    }

}
