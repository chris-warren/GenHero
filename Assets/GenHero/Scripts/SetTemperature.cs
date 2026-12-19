using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Send the temperature slider value to modelInputSelection.Temperature.
/// </summary>
public class SetTemperature : MonoBehaviour
{
    /// <summary>
    /// Temperature slider.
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
    /// Stores the chosen temperature, called when the slider changes.
    /// </summary>
    /// <param name="value">New slider value.</param>
    void OnValueChanged(float value)
    {
        // Always use a "." for decimals so Python can read the number
        string text = value.ToString("0.00", CultureInfo.InvariantCulture);
        modelInputSelection.Temperature = text;
        valueText.text = text;
    }
}
