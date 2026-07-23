using MixedReality.Toolkit;
using MixedReality.Toolkit.UX;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ButtonsToggle : MonoBehaviour
{
    #region Default I think
    [SerializeField]
    private List<StatefulInteractable> toggles = new List<StatefulInteractable>();

    public List<StatefulInteractable> Toggles
    {
        get => toggles;
        set
        {
            if (value != null && toggles != value)
            {
                if (toggles != null)
                {
                    RemoveSelectionListeners();
                }
                toggles = value;
                if (!allowMultipleSelection)
                {
                    SetSingleSelection();
                }
                AddSelectionListeners();
            }
        }
    }

    [SerializeField]
    private bool allowSwitchOff = false;

    public bool AllowSwitchOff
    {
        get => allowSwitchOff;
        set
        {
            allowSwitchOff = value;
            foreach (var toggle in Toggles)
            {
                if (toggle == null) { continue; }
                toggle.ToggleMode = value ? StatefulInteractable.ToggleType.Toggle : StatefulInteractable.ToggleType.OneWayToggle;
            }
        }
    }

    [SerializeField]
    private bool allowMultipleSelection = false;

    public bool AllowMultipleSelection
    {
        get => allowMultipleSelection;
        set
        {
            allowMultipleSelection = value;
            if (!allowMultipleSelection)
            {
                SetSingleSelection();
            }
        }
    }

    [SerializeField] public List<int> selectedIndices = new List<int>();

    private ToggleSelectedEvent onToggleSelected = new ToggleSelectedEvent();

    public ToggleSelectedEvent OnToggleSelected
    {
        get => onToggleSelected;
    }

    private List<UnityAction<float>> toggleActions = new List<UnityAction<float>>();

    private void OnValidate()
    {
        AllowSwitchOff = allowSwitchOff;
    }

    private void Start()
    {
        if (toggles == null || toggles.Count == 0)
        {
            toggles ??= new List<StatefulInteractable>();
            foreach (Transform child in transform)
            {
                var interactable = child.GetComponent<StatefulInteractable>();
                if (interactable != null && interactable.ToggleMode != StatefulInteractable.ToggleType.Button)
                {
                    toggles.Add(interactable);
                }
            }
        }
        if (Toggles != null && toggleActions.Count == 0)
        {
            AddSelectionListeners();
            if (!allowMultipleSelection && selectedIndices.Count == 0)
            {
                SetSingleSelection();
            }
        }
        AllowSwitchOff = allowSwitchOff;
    }

    public void SetSelection(int index)
    {
        if (index < 0 || Toggles.Count <= index || Toggles == null || !isActiveAndEnabled)
        {
            Debug.LogWarning("Index out of range of ToggleCollection: " + index);
            return;
        }

        if (!allowMultipleSelection)
        {
            selectedIndices.Clear();
            selectedIndices.Add(index);
            OnSelection(index);
        }
        else
        {
            if (selectedIndices.Contains(index))
            {
                selectedIndices.Remove(index);
                Toggles[index].ForceSetToggled(false);
            }
            else
            {
                selectedIndices.Add(index);
                Toggles[index].ForceSetToggled(true);
                OnToggleSelected?.Invoke(index);
            }
        }
    }

    private void SetSingleSelection()
    {
        if (selectedIndices.Count > 0)
        {
            int index = Mathf.Clamp(selectedIndices[0], 0, toggles.Count - 1);
            selectedIndices.Clear();
            selectedIndices.Add(index);
            OnSelection(index);
        }
    }

    protected virtual void OnSelection(int index)
    {
        for (int i = 0; i < Toggles.Count; i++)
        {
            if (Toggles[i] == null) { continue; }

            if (!allowMultipleSelection)
            {
                Toggles[i].ForceSetToggled(index == i);
            }
        }   
        OnToggleSelected?.Invoke(index);
    }

    private void AddSelectionListeners()
    {
        for (int i = 0; i < Toggles.Count; i++)
        {
            if (Toggles[i] == null) { continue; }

            int itemIndex = i;
            UnityAction<float> toggleAction = (_) => SetSelection(itemIndex);
            toggleActions.Add(toggleAction);

            Toggles[i].IsToggled.OnEntered.AddListener(toggleAction);
            if (allowMultipleSelection)
            {
                Toggles[i].IsToggled.OnExited.AddListener(toggleAction);
            }

            Toggles[i].ToggleMode = allowSwitchOff ? StatefulInteractable.ToggleType.Toggle : StatefulInteractable.ToggleType.OneWayToggle;
        }
    }

    private void RemoveSelectionListeners()
    {
        for (int i = 0; i < toggleActions.Count; i++)
        {
            if (Toggles[i] == null) { continue; }

            Toggles[i].IsToggled.OnEntered.RemoveListener(toggleActions[i]);
            if (allowMultipleSelection)
            {
                Toggles[i].IsToggled.OnExited.RemoveListener(toggleActions[i]);
            }
        }

        toggleActions.Clear();
    }

    private void OnDestroy()
    {
        RemoveSelectionListeners();
    }

    public void ResetSelections()
    {
        selectedIndices.Clear(); 

        foreach (var toggle in Toggles)
        {
            if (toggle != null)
            {
                toggle.ForceSetToggled(false); 
            }
        }
        // Optionally invoke any events if needed
        // OnToggleSelected?.Invoke(-1); // or another way to indicate no selection
    }
    #endregion
}
