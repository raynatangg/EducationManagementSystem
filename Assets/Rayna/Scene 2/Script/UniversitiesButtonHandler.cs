using UnityEngine;
using UnityEngine.UI;

public class UniversitiesButtonHandler : MonoBehaviour
{
    public static UniversitiesButtonHandler activeButton;
    private Outline outline;
    public string universityName;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        outline.enabled = false; 
    }

    #region Outline
    public void OnButtonClick()
    {
        if (activeButton != null && activeButton != this)
        {
            activeButton.DeactivateOutline();
        }
        ActivateOutline();
        activeButton = this;
    }

    private void ActivateOutline()
    {
        outline.enabled = true;
    }

    private void DeactivateOutline()
    {
        outline.enabled = false;
    }
    #endregion

    #region Getting University Name
    public string GetUniversityName()
    {
        return universityName;
    }
    #endregion
}
