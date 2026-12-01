
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using System.Collections.Generic;
 
[RequireComponent(typeof(AudioSource))]
public class AudioPlayer : MonoBehaviour
{
    string songPath;
    string chartPath;

    public double leadIn = 20.0; 
    public bool isPlaying;
    double songStartDsp;
    public double resolution;
    public double BPM;
    public NoteSpawner noteSpawner;
    bool songFinished = false;
    public ResultsMenu resultsMenu;
    public NoteDetector noteDetector;


    public List<Note> notes = new List<Note>();
 
    AudioSource source;

    public double GetSongStartDsp()
    {
        return songStartDsp;
    }
 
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

    public double GetSongTime(){
        return AudioSettings.dspTime - songStartDsp;
    }

    public void StartSong(){
        songStartDsp = AudioSettings.dspTime + leadIn;
        source.PlayScheduled(songStartDsp);
        isPlaying = true;
    }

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
            else if (line == "[ExpertSingle]" || line == "[MediumSingle]")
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
                    BPM = double.Parse(syncParts[1].Trim()) / 1000;
                }
            }

        }
    }
}
 
public class Note
    {
        public long tick;       // position in the file, kept for debugging
        public int lane;        // 0-4: green, red, yellow, blue, orange
        public double time;     // seconds into the song, filled in after parsing

        public bool judged;     // set once it's been hit or missed
        public bool wasHit;     // true = hit, false = missed (only meaningful once judged)
        
        public Note(long tick, int lane, double time)
        {
            this.tick = tick;
            this.lane = lane;
            this.time = time;
        }
    }



