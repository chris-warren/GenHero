using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Reads the number keys 1-5 as note presses and sends inputs to NoteDetector. Lights up pressed lane targets while the key is held.
/// </summary>
public class InputHandler : MonoBehaviour
{
    /// <summary>
    /// Target object for lane 0 at x = 0.
    /// </summary>
    public GameObject lane0Target;
    /// <summary>
    /// Target object for lane 1 at x = 0.
    /// </summary>
    public GameObject lane1Target;
    /// <summary>
    /// Target object for lane 2 at x = 0.
    /// </summary>
    public GameObject lane2Target;
    /// <summary>
    /// Target object for lane 3 at x = 0.
    /// </summary>
    public GameObject lane3Target;
    /// <summary>
    /// Target object for lane 4 at x = 0.
    /// </summary>
    public GameObject lane4Target;

    /// <summary>
    /// Pass lane presses to the NoteDetector to determine hits.
    /// </summary>
    public NoteDetector noteDetector;

    /// <summary>
    /// Each target's normal colour, read at start.
    /// </summary>
    [HideInInspector] public Color[] normalColors = new Color[5];
    /// <summary>
    /// Each target's colour while the key is held, calculated at start.
    /// </summary>
    [HideInInspector] public Color[] pressedColors = new Color[5];
    /// <summary>
    /// Amount to brighten each target while held.
    /// </summary>
    public float brightenAmount = 0.6f;

    /// <summary>
    /// Stores each target's normal colour and calculates its pressed colour.
    /// </summary>
    void Start()
    {
        // Pressed color = Lerp(normal, white, brightenAmount)
        normalColors[0] = lane0Target.GetComponent<Renderer>().material.color;
        pressedColors[0] = Color.Lerp(normalColors[0], Color.white, brightenAmount);
        
        normalColors[1] = lane1Target.GetComponent<Renderer>().material.color;
        pressedColors[1] = Color.Lerp(normalColors[1], Color.white, brightenAmount);

        normalColors[2] = lane2Target.GetComponent<Renderer>().material.color;
        pressedColors[2] = Color.Lerp(normalColors[2], Color.white, brightenAmount);

        normalColors[3] = lane3Target.GetComponent<Renderer>().material.color;
        pressedColors[3] = Color.Lerp(normalColors[3], Color.white, brightenAmount);

        normalColors[4] = lane4Target.GetComponent<Renderer>().material.color;
        pressedColors[4] = Color.Lerp(normalColors[4], Color.white, brightenAmount);
    }

    /// <summary>
    /// On key press, brighten the target and trigger noteDetector.
    /// </summary>
    void Update()
    {
        // no keyboard connected
        if (Keyboard.current == null) return;

        // check for key presses
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            lane0Target.GetComponent<Renderer>().material.color = pressedColors[0];
            noteDetector.LanePressed(0);
        }
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            lane1Target.GetComponent<Renderer>().material.color = pressedColors[1];
            noteDetector.LanePressed(1);
        }
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            lane2Target.GetComponent<Renderer>().material.color = pressedColors[2];
            noteDetector.LanePressed(2);
        }
        if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            lane3Target.GetComponent<Renderer>().material.color = pressedColors[3];
            noteDetector.LanePressed(3);
        }
        if (Keyboard.current.digit5Key.wasPressedThisFrame)
        {
            lane4Target.GetComponent<Renderer>().material.color = pressedColors[4];
            noteDetector.LanePressed(4);
        }

        // check for key releases
        if (Keyboard.current.digit1Key.wasReleasedThisFrame)
        {
            lane0Target.GetComponent<Renderer>().material.color = normalColors[0];
        }
        if (Keyboard.current.digit2Key.wasReleasedThisFrame)
        {
            lane1Target.GetComponent<Renderer>().material.color = normalColors[1];
        }
        if (Keyboard.current.digit3Key.wasReleasedThisFrame)
        {
            lane2Target.GetComponent<Renderer>().material.color = normalColors[2];
        }
        if (Keyboard.current.digit4Key.wasReleasedThisFrame)
        {
            lane3Target.GetComponent<Renderer>().material.color = normalColors[3];
        }
        if (Keyboard.current.digit5Key.wasReleasedThisFrame)
        {
            lane4Target.GetComponent<Renderer>().material.color = normalColors[4];
        }


    }
}
