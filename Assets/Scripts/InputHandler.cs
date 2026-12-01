using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public GameObject lane0Target;
    public GameObject lane1Target;
    public GameObject lane2Target;
    public GameObject lane3Target;
    public GameObject lane4Target;

    public NoteDetector noteDetector;

    public Color[] normalColors = new Color[5];
    public Color[] pressedColors = new Color[5];
    public float brightenAmount = 0.6f;

    // Start is called before the first frame update
    void Start()
    {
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

    // Update is called once per frame
    void Update()
    {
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
        if (Keyboard.current != null && Keyboard.current.digit1Key.wasReleasedThisFrame)
        {
            lane0Target.GetComponent<Renderer>().material.color = normalColors[0];
        }
        if (Keyboard.current != null && Keyboard.current.digit2Key.wasReleasedThisFrame)
        {
            lane1Target.GetComponent<Renderer>().material.color = normalColors[1];
        }
        if (Keyboard.current != null && Keyboard.current.digit3Key.wasReleasedThisFrame)
        {
            lane2Target.GetComponent<Renderer>().material.color = normalColors[2];
        }
        if (Keyboard.current != null && Keyboard.current.digit4Key.wasReleasedThisFrame)
        {
            lane3Target.GetComponent<Renderer>().material.color = normalColors[3];
        }
        if (Keyboard.current != null && Keyboard.current.digit5Key.wasReleasedThisFrame)
        {
            lane4Target.GetComponent<Renderer>().material.color = normalColors[4];
        }


    }
}
