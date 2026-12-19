using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Debugging tool that plays a click on every note's hit time.
/// Use this to make note alignment problems easier to hear. Turned off by default with clicksEnabled.
/// </summary>
public class ClickTrack : MonoBehaviour
{
    /// <summary>
    /// Source of the notes and song clock.
    /// </summary>
    public AudioPlayer audioPlayer;
    /// <summary>
    /// Plays clicks when true.
    /// </summary>
    public bool clicksEnabled = false;
    /// <summary>
    /// Volume of each click.
    /// </summary>
    [Range(0f, 1f)] public float clickVolume = 0.8f;

    /// <summary>
    /// Seconds ahead of the song time that clicks are scheduled.
    /// </summary>
    const double ScheduleAhead = 0.2;
    /// <summary>
    /// Number of audio sources so clicks close together can overlap.
    /// </summary>
    const int SourceCount = 16;

    /// <summary>
    /// Audio sources used to play clicks.
    /// </summary>
    AudioSource[] sources;
    /// <summary>
    /// Index of the next audio source to use.
    /// </summary>
    int nextSource = 0;
    /// <summary>
    /// Index of the next note to schedule a click for.
    /// </summary>
    int noteIndex = 0;
    /// <summary>
    /// Time of the last scheduled click, so chords only click once.
    /// </summary>
    double lastClickTime = -1;

    /// <summary>
    /// Creates the click sound and the audio sources that play it.
    /// </summary>
    void Start()
    {
        AudioClip click = MakeClick();

        sources = new AudioSource[SourceCount];
        for (int i = 0; i < SourceCount; i++)
        {
            sources[i] = gameObject.AddComponent<AudioSource>();
            sources[i].clip = click;
            sources[i].playOnAwake = false;
        }
    }

    /// <summary>
    /// Schedules a click for every note that is about to be hit.
    /// </summary>
    void Update()
    {
        if (!clicksEnabled || !audioPlayer.isPlaying) return;

        List<Note> notes = audioPlayer.notes;
        double songTime = audioPlayer.GetSongTime();
        double songStartDsp = audioPlayer.GetSongStartDsp();

        while (noteIndex < notes.Count && notes[noteIndex].time <= songTime + ScheduleAhead)
        {
            Note note = notes[noteIndex];
            noteIndex++;

            if (note.time == lastClickTime) continue;
            if (note.time < songTime) continue;
            lastClickTime = note.time;

            AudioSource source = sources[nextSource];
            nextSource = (nextSource + 1) % SourceCount;

            source.volume = clickVolume;
            source.PlayScheduled(songStartDsp + note.time);
        }
    }

    /// <summary>
    /// Creates a short 2 kHz click that fades out.
    /// </summary>
    /// <returns>The click sound.</returns>
    AudioClip MakeClick()
    {
        int sampleRate = AudioSettings.outputSampleRate;
        int length = (int)(sampleRate * 0.03f);
        float[] samples = new float[length];

        for (int i = 0; i < length; i++)
        {
            float t = (float)i / sampleRate;
            float fade = 1f - (float)i / length;
            samples[i] = Mathf.Sin(2f * Mathf.PI * 2000f * t) * fade * fade;
        }

        AudioClip clip = AudioClip.Create("Click", length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
