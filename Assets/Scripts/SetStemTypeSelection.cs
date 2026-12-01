using TMPro;
using UnityEngine;

public class setStemTypeSelection : MonoBehaviour
{
    public TMP_Dropdown dropdown;

    void Start()
    {
        dropdown.onValueChanged.AddListener(OnSelectionChanged);
        OnSelectionChanged(dropdown.value);   // record the starting selection too
    }

    void OnSelectionChanged(int index)
    {
        modelInputSelection.StemTypeSelection = index;
        Debug.Log($"Selected stem type: {modelInputSelection.StemTypes[index]}");
    }
}
