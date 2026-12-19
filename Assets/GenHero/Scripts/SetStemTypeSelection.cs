using TMPro;
using UnityEngine;

/// <summary>
/// Send the stem separation preprocessing settings to modelInputSelection.StemTypeSelection.
/// </summary>
public class SetStemTypeSelection : MonoBehaviour
{
    /// <summary>
    /// Stem dropdown selector, must be the same order as modelInputSelection.StemTypes.
    /// </summary>
    public TMP_Dropdown dropdown;

    /// <summary>
    /// Listens for dropdown changes and records the starting value.
    /// </summary>
    void Start()
    {
        dropdown.onValueChanged.AddListener(OnSelectionChanged);
        OnSelectionChanged(dropdown.value);
    }

    /// <summary>
    /// Stores the chosen stem selection index.
    /// </summary>
    /// <param name="index">Index of the selected stem separation option.</param>
    void OnSelectionChanged(int index)
    {
        modelInputSelection.StemTypeSelection = index;
        Debug.Log($"Selected stem type: {modelInputSelection.StemTypes[index]}");
    }
}
