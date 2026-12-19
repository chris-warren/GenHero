using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Creates note objects with sufficient time before they are to be hit.
/// </summary>
public class NoteSpawner : MonoBehaviour
{

    /// <summary>
    /// Audio player object used to get song clock source.
    /// </summary>
    public AudioPlayer audioPlayer;
    /// <summary>
    /// List of notes set by the AudioPlayer.
    /// </summary>
    [HideInInspector] public List<Note> notes;
    /// <summary>
    /// Flag to control when to start spawning notes, set by the AudioPlayer.
    /// </summary>
    [HideInInspector] public bool startSpawning;
    /// <summary>
    /// Note object prefab.
    /// </summary>
    public NoteControl notePrefab;
    /// <summary>
    /// Index to look for next note in notes list.
    /// </summary>
    [HideInInspector] public int noteIndex;
    /// <summary>
    /// Speed that notes fall down screen in world units per second.
    /// </summary>
    public float scrollSpeed = 12f;
    /// <summary>
    /// Seconds before the hit time that a note spawns, calculated from spawnDistance and scrollSpeed.
    /// </summary>
    [HideInInspector] public float lookAhead;
    /// <summary>
    /// Distance from strike line where notes will be spawned in world units.
    /// </summary>
    public float spawnDistance = 100f;
    /// <summary>
    /// List containing all material colours used for notes: [green, red, yellow, blue, orange].
    /// </summary>
    public Material[] materials = new Material[5];

    /// <summary>
    /// Resets spawning and calculates the lookahead.
    /// </summary>
    void Start()
    {
        startSpawning = false;
        noteIndex = 0;
        // lookahead = distance ÷ speed
        lookAhead = spawnDistance / scrollSpeed;
    }

    /// <summary>
    /// Spawns every note now within the lookahead.
    /// </summary>
    void Update()
    {
        if (startSpawning)
        {

            double songTime = audioPlayer.GetSongTime();
            while (noteIndex < notes.Count && notes[noteIndex].time <= songTime + lookAhead)
            {
                Spawn(notes[noteIndex]);
                noteIndex++;
            }

        }
    }

    /// <summary>
    /// Create the note object and set required note parameters.
    /// </summary>
    /// <param name="note">Note to create an object for.</param>
    void Spawn(Note note)
    {
        // Lanes are 2 units apart with lane 2 centered on z = 0
        float z = (note.lane - 2) * 2f;
        float x = -1 * spawnDistance;
        Vector3 notePosition = new Vector3(x, 0.5f, z);
        NoteControl obj = Instantiate(notePrefab, notePosition, Quaternion.identity);
        obj.note = note;
        obj.spawner = this;
        obj.GetComponent<Renderer>().material = materials[note.lane];
    }
}
