using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Send the repetition penalty slider value to modelInputSelection.RepPenalty.
/// </summary>
public class SetRepPenalty : MonoBehaviour
{
    /// <summary>
    /// Repetition penalty slider.
    /// </summary>
    public Slider slider;
    /// <summary>
    /// Text that shows the current slider value.
    /// </summary>
    public TMP_Text valueText;

    /// <summary>
    /// Listens for slider changes and records starting value.
    /// </summary>
    void Start()
    {
        slider.onValueChanged.AddListener(OnValueChanged);
        OnValueChanged(slider.value);
    }

    /// <summary>
    /// Stores the chosen repetition penalty, called when the slider changes.
    /// </summary>
    /// <param name="value">New slider value.</param>
    void OnValueChanged(float value)
    {
        // Always use a "." for decimals so Python can read the number
        string text = value.ToString("0.0", CultureInfo.InvariantCulture);
        modelInputSelection.RepPenalty = text;
        valueText.text = text;
    }
}
