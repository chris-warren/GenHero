using UnityEngine;
using TMPro;

public class NoteDetector : MonoBehaviour
{

    public AudioPlayer audioPlayer;
    public float noteWindow = 0.1f;
    public int oldestNoteIndex;
    public NoteSpawner spawner;

    public int score = 0;
    public int pointsPerHit = 100;

    public TMP_Text scoreText;

    // Start is called before the first frame update
    void Start()
    {
        oldestNoteIndex = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (!audioPlayer.isPlaying) return;

        double songTime = audioPlayer.GetSongTime();

        while (oldestNoteIndex < spawner.noteIndex)
        {
            if (spawner.notes[oldestNoteIndex].judged == true)
            {
                // already hit, move past it
                oldestNoteIndex++;
            }
            else if (songTime > spawner.notes[oldestNoteIndex].time + noteWindow)
            {
                // window has passed without a hit: it's a miss
                spawner.notes[oldestNoteIndex].judged = true;
                spawner.notes[oldestNoteIndex].wasHit = false;
                oldestNoteIndex++;
            }
            else
            {
                // oldest note is still hittable, nothing more to do this frame
                break;
            }
        }
    }

    public void LanePressed(int lane)
    {
        double songTime = audioPlayer.GetSongTime();
        for (int i = oldestNoteIndex; i < spawner.noteIndex; i++)
        {
            if (spawner.notes[i].lane == lane && spawner.notes[i].judged == false)
            {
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
