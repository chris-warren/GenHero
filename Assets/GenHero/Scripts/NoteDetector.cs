using UnityEngine;
using TMPro;

/// <summary>
/// Judges notes as hits or misses and keeps track of score.
/// </summary>
public class NoteDetector : MonoBehaviour
{

    /// <summary>
    /// Source of the song clock and isPlaying variable.
    /// </summary>
    public AudioPlayer audioPlayer;
    /// <summary>
    /// Seconds on each side of a notes time to count as a hit.
    /// </summary>
    public float noteWindow = 0.1f;
    /// <summary>
    /// Index of earliest note that has not been judged.
    /// </summary>
    [HideInInspector] public int oldestNoteIndex;
    /// <summary>
    /// Spawner used to get list of notes and the noteIndex.
    /// </summary>
    public NoteSpawner spawner;

    /// <summary>
    /// Current score.
    /// </summary>
    [HideInInspector] public int score = 0;
    /// <summary>
    /// Number of points awarded per hit note.
    /// </summary>
    public int pointsPerHit = 100;

    /// <summary>
    /// On screen score display.
    /// </summary>
    public TMP_Text scoreText;

    /// <summary>
    /// Starts judging from the first note.
    /// </summary>
    void Start()
    {
        oldestNoteIndex = 0;
    }

    /// <summary>
    /// Marks notes as misses once their window has passed.
    /// </summary>
    void Update()
    {
        if (!audioPlayer.isPlaying) return;

        double songTime = audioPlayer.GetSongTime();

        while (oldestNoteIndex < spawner.noteIndex)
        {
            if (spawner.notes[oldestNoteIndex].judged == true)
            {
                // already hit
                oldestNoteIndex++;
            }
            else if (songTime > spawner.notes[oldestNoteIndex].time + noteWindow)
            {
                // window has passed without a hit, mark miss
                spawner.notes[oldestNoteIndex].judged = true;
                spawner.notes[oldestNoteIndex].wasHit = false;
                oldestNoteIndex++;
            }
            else
            {
                // oldest note is still hittable do nothing
                break;
            }
        }
    }

    /// <summary>
    /// Called by InputHandler when a game key is pressed, marks the earliest unjudged note in that lane
    /// within its window as a hit and adds points.
    /// </summary>
    /// <param name="lane">Lane index of key pressed (0-4).</param>
    public void LanePressed(int lane)
    {
        double songTime = audioPlayer.GetSongTime();
        for (int i = oldestNoteIndex; i < spawner.noteIndex; i++)
        {
            if (spawner.notes[i].lane == lane && spawner.notes[i].judged == false)
            {
                // input counts as a hit if it is within noteWindow seconds of the notes time
                if (songTime >= spawner.notes[i].time - noteWindow && songTime <= spawner.notes[i].time + noteWindow)
                {
                    spawner.notes[i].judged = true;
                    spawner.notes[i].wasHit = true;
                    score += pointsPerHit;
                    scoreText.text = $"Score: {score}";
                    return;
                }
            }
        }
    }
}
