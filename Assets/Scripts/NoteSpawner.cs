using System.Collections.Generic;
using UnityEngine;

public class NoteSpawner : MonoBehaviour
{

    public AudioPlayer audioPlayer;
    public List<Note> notes;
    public bool startSpawning;
    public NoteControl notePrefab;
    public int noteIndex;
    public float scrollSpeed = 8f;
    public float lookAhead;
    public float spawnDistance = 100f;
    public Material[] materials = new Material[5];

    // Start is called before the first frame update
    void Start()
    {
        startSpawning = false;
        noteIndex = 0;
        lookAhead = spawnDistance / scrollSpeed;
    }

    // Update is called once per frame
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

    void StartSpawning(){

    }
    void Spawn(Note note)
    {
        float z = (note.lane - 2) * 2f;
        float x = -100f;
        Vector3 notePosition = new Vector3(x, 0.5f, z);
        NoteControl obj = Instantiate(notePrefab, notePosition, Quaternion.identity);
        obj.note = note;
        obj.spawner = this;
        obj.GetComponent<Renderer>().material = materials[note.lane];
    }
}
