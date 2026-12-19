
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using System.Collections.Generic;
 
/// <summary>
/// Loads the song and chart selected from the menu, starts playing audio and provides the song clock.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioPlayer : MonoBehaviour
{
    /// <summary>
    /// Path to audio file.
    /// </summary>
    string songPath;
    /// <summary>
    /// Path to chart file.
    /// </summary>
    string chartPath;

    /// <summary>
    /// Seconds of silence before the song starts.
    /// </summary>
    public double leadIn = 5.0;
    /// <summary>
    /// True once song has started.
    /// </summary>
    [HideInInspector] public bool isPlaying;
    /// <summary>
    /// DSP time that the song started.
    /// </summary>
    double songStartDsp;
    /// <summary>
    /// Ticks per beat, read from chart file.
    /// </summary>
    [HideInInspector] public double resolution;
    /// <summary>
    /// Beats per minute, read from chart file.
    /// </summary>
    [HideInInspector] public double BPM;
    /// <summary>
    /// Receives parsed notes.
    /// </summary>
    public NoteSpawner noteSpawner;
    /// <summary>
    /// True once song has finished.
    /// </summary>
    bool songFinished = false;
    /// <summary>
    /// Shown when song ends.
    /// </summary>
    public ResultsMenu resultsMenu;
    /// <summary>
    /// Source of final score.
    /// </summary>
    public NoteDetector noteDetector;


    /// <summary>
    /// List of parsed notes.
    /// </summary>
    [HideInInspector] public List<Note> notes = new List<Note>();
 
    /// <summary>
    /// AudioSource that plays the song.
    /// </summary>
    AudioSource source;

    /// <summary>
    /// Returns songStartDsp used by click track.
    /// </summary>
    public double GetSongStartDsp()
    {
        return songStartDsp;
    }
 
    /// <summary>
    /// Loads audio file, parses chart file, gives notes to the spawner, schedules the song, starts spawning.
    /// Uses a coroutine to make loading the audio file asynchronous.
    /// </summary>
    IEnumerator Start()
    {
        songPath  = SongSelection.SongPath;
        chartPath = SongSelection.ChartPath;

        source = GetComponent<AudioSource>();
 
        // Load the song.
        string extension = Path.GetExtension(songPath).ToLower();
        AudioType audioType = AudioType.OGGVORBIS;
        if (extension == ".mp3")
        {
            audioType = AudioType.MPEG;
        }
        else if (extension == ".wav")
        {
            audioType = AudioType.WAV;
        }
        using (var req = UnityWebRequestMultimedia.GetAudioClip("file://" + songPath, audioType))
        {
            yield return req.SendWebRequest();
 
            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to load song: " + req.error);
                yield break;
            }
 
            source.clip = DownloadHandlerAudioClip.GetContent(req);
        }
        ParseChart();
        noteSpawner.notes = notes;
        StartSong();
        noteSpawner.startSpawning = true;
        
    }

    /// <summary>
    /// Ends the song once the audio is over or 2 seconds after the last note, whichever is later, then shows the results screen.
    /// </summary>
    void Update()
    {
        if (!isPlaying || songFinished) return;

        double lastNoteTime = notes.Count > 0 ? notes[notes.Count - 1].time : 0;
        double endTime = System.Math.Max(source.clip.length, lastNoteTime + 2.0);

        if (GetSongTime() > endTime)
        {
            songFinished = true;
            isPlaying = false;
            resultsMenu.Show(noteDetector.score);
        }
    }

    /// <summary>
    /// Gets time in seconds since the audio has started, read from the DSP clock.
    /// Song time is negative during leadIn.
    /// </summary>
    public double GetSongTime(){
        return AudioSettings.dspTime - songStartDsp;
    }

    /// <summary>
    /// Schedules the song to start after leadIn seconds.
    /// </summary>
    public void StartSong(){
        songStartDsp = AudioSettings.dspTime + leadIn;
        source.PlayScheduled(songStartDsp);
        isPlaying = true;
    }

    /// <summary>
    /// Reads the resolution, BPM and notes from the chart file and creates a Note for each note.
    /// </summary>
    public void ParseChart(){

        string chartText = File.ReadAllText(chartPath);
        string[] lines = chartText.Split('\n');
        string currentSection = "";
        foreach (string rawLine in lines)
        {
            
            string line = rawLine.Trim();
            // skip non useful lines
            if (line.Length == 0) continue;
            if (line == "{") continue;
            if (line == "}") continue;
            // detect section of chart
            if (line == "[Song]")
            {
                currentSection = "Song";
                continue;
            }
            else if (line == "[SyncTrack]")
            {
                currentSection = "SyncTrack";
                continue;
            }
            else if (line == "[ExpertSingle]")
            {
                currentSection = "ExpertSingle";
                continue;
            }

            // handle note parsing
            if (currentSection == "ExpertSingle")
            {

                string[] noteParts = line.Split('=');
                long tick = long.Parse(noteParts[0].Trim());
                int lane = int.Parse(noteParts[1].Trim().Split(" ")[1]);
                // this assumes that we have already seen BPM and resolution earlier in the file
                // Seconds = (tick ÷ resolution) beats × (60 ÷ BPM) seconds per beat
                double time = tick / resolution * 60f / BPM;
                if (lane >= 0 && lane <= 4)
                {
                    notes.Add(new Note(tick, lane, time));
                }
                
            }
            // handle song data parsing
            else if (currentSection == "Song")
            {
                string[] songParts = line.Split('=');
                if (songParts[0].Trim() == "Resolution")
                {
                    resolution = double.Parse(songParts[1].Trim());
                }
            }
            // handle sync track data parsing
            else if (currentSection == "SyncTrack")
            {
                string[] syncParts = line.Split('=');
                syncParts = syncParts[1].Trim().Split(' ');
                if (syncParts[0].Trim() == "B")
                {
                    // chart files store BPM × 1000
                    BPM = double.Parse(syncParts[1].Trim()) / 1000;
                }
            }

        }
    }
}
 
/// <summary>
/// One note from the chart file and its judgment status.
/// </summary>
public class Note
    {
        /// <summary>
        /// Position in the chart file in ticks.
        /// </summary>
        public long tick;
        /// <summary>
        /// Lane number for this note, 0-4.
        /// </summary>
        public int lane;
        /// <summary>
        /// Seconds from the start of the song when the note should be hit.
        /// </summary>
        public double time;

        /// <summary>
        /// Set once the note has been hit or missed.
        /// </summary>
        public bool judged;
        /// <summary>
        /// True if hit false if missed.
        /// </summary>
        public bool wasHit;
        
        /// <summary>
        /// Creates a note object.
        /// </summary>
        /// <param name="tick">Position in the chart file in ticks.</param>
        /// <param name="lane">Lane number for this note.</param>
        /// <param name="time">Seconds from the start of the song when the note should be hit.</param>
        public Note(long tick, int lane, double time)
        {
            this.tick = tick;
            this.lane = lane;
            this.time = time;
        }
    }



