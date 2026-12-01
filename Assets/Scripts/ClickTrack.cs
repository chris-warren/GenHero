using System.Collections.Generic;
using UnityEngine;

public class ClickTrack : MonoBehaviour
{
    public AudioPlayer audioPlayer;
    public bool clicksEnabled = true;
    [Range(0f, 1f)] public float clickVolume = 0.8f;

    const double ScheduleAhead = 0.2;   // seconds; schedule clicks shortly before they play
    const int SourceCount = 16;

    AudioSource[] sources;
    int nextSource = 0;
    int noteIndex = 0;
    double lastClickTime = -1;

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

            if (note.time == lastClickTime) continue;   // one click per chord
            if (note.time < songTime) continue;         // too late to schedule accurately
            lastClickTime = note.time;

            AudioSource source = sources[nextSource];
            nextSource = (nextSource + 1) % SourceCount;

            source.volume = clickVolume;
            source.PlayScheduled(songStartDsp + note.time);
        }
    }

    // A short, sharp 2 kHz click that fades out over 30 ms.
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