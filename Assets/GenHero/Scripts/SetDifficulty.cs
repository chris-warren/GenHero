using TMPro;
using UnityEngine;

/// <summary>
/// Send the difficulty dropdown choice to modelInputSelection.Difficulty.
/// </summary>
public class SetDifficulty : MonoBehaviour
{
    /// <summary>
    /// Difficulty dropdown selector.
    /// </summary>
    public TMP_Dropdown dropdown;
    /// <summary>
    /// Available difficulty values.
    /// </summary>
    public static string[] difficulties = {"easy", "medium", "hard", "expert"};

    /// <summary>
    /// Listens for dropdown changes and records starting value.
    /// </summary>
    void Start()
    {
        dropdown.onValueChanged.AddListener(OnSelectionChanged);
        OnSelectionChanged(dropdown.value);
    }

    /// <summary>
    /// Stores the chosen difficulty, called when the dropdown changes.
    /// </summary>
    /// <param name="index">Index of the selected dropdown option.</param>
    void OnSelectionChanged(int index)
    {
        modelInputSelection.Difficulty = difficulties[index];
        Debug.Log($"Selected difficulty: {modelInputSelection.Difficulty}");
    }
}
