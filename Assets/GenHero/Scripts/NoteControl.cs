using UnityEngine;

/// <summary>
/// Moves a note object and shows hit / misses.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class NoteControl : MonoBehaviour
{
    /// <summary>
    /// The note controlled by this class, set by NoteSpawner.
    /// </summary>
    [HideInInspector] public Note note;
    /// <summary>
    /// Spawner that created this note.
    /// </summary>
    [HideInInspector] public NoteSpawner spawner;
    /// <summary>
    /// Seconds after a miss that the object is destroyed.
    /// </summary>
    float despawnDelay = 0.5f;
    /// <summary>
    /// Whether this object has had its colour changed for a miss.
    /// </summary>
    bool greyedOut;

    /// <summary>
    /// Moves the note, destroys it if hit or despawnDelay has passed and greys out misses.
    /// </summary>
    void Update()
    {
        double songTime = spawner.audioPlayer.GetSongTime();
        double timeUntilHit = note.time - songTime;

        // x = -(time until hit) × speed
        // note reaches x = 0 exactly on time
        float x = -(float)timeUntilHit * spawner.scrollSpeed;
        transform.position = new Vector3(x, transform.position.y, transform.position.z);

        if (timeUntilHit < -despawnDelay)
        {
            Destroy(gameObject);
        }

        if (note.judged && note.wasHit)
        {
            Destroy(gameObject);
        }
        if (note.judged && !note.wasHit && !greyedOut)
        {
            GetComponent<Renderer>().material.color = Color.grey;
            greyedOut = true;
        }
    }
}
