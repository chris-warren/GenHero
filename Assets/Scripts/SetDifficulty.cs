using TMPro;
using UnityEngine;

public class setDifficulty : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    public static string[] difficulties = {"easy", "medium", "hard", "expert"};

    void Start()
    {
        dropdown.onValueChanged.AddListener(OnSelectionChanged);
        OnSelectionChanged(dropdown.value);   // record the starting selection too
    }

    void OnSelectionChanged(int index)
    {
        modelInputSelection.Difficulty = difficulties[index];
        Debug.Log($"Selected difficulty: {modelInputSelection.Difficulty}");
    }
}
