using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public string generatedChartsDir = "/home/chris/school/csc586a/GenHero/GeneratedCharts";
    public string inputSongsDir = "/home/chris/school/csc586a/GenHero/Songs";

    public Transform generatedListContent;   // PlayList > Viewport > Content
    public Button songButtonPrefab;

    public Transform inputSongsContent;

    private string[] SupportedExtensions = { ".ogg", ".mp3", ".wav" };


    public void RefreshGeneratedList()
    {
        // remove old buttons so refreshing doesn't create duplicates
        foreach (Transform child in generatedListContent)
        {
            Destroy(child.gameObject);
        }

        if (!Directory.Exists(generatedChartsDir))
        {
            Debug.LogWarning($"Charts folder not found: {generatedChartsDir}");
            return;
        }

        foreach (string folder in Directory.GetDirectories(generatedChartsDir))
        {
            string chartPath = Path.Combine(folder, "notes.chart");
            if (!File.Exists(chartPath)) continue;

            string songPath = FindSongAudio(folder, chartPath);
            if (songPath == null)
            {
                Debug.LogWarning($"No playable audio for {folder}");
                continue;
            }

            Button button = Instantiate(songButtonPrefab, generatedListContent);
            button.GetComponentInChildren<TMP_Text>().text = Path.GetFileName(folder);
            button.onClick.AddListener(() => OnSongClicked(chartPath, songPath));
        }
    }

    public void RefreshInputSongList()
    {
        // remove old buttons so refreshing doesn't create duplicates
        foreach (Transform child in inputSongsContent)
        {
            Destroy(child.gameObject);
        }

        if (!Directory.Exists(inputSongsDir))
        {
            Debug.LogWarning($"Songs folder not found: {inputSongsDir}");
            return;
        }

        foreach (string songPath in Directory.GetFiles(inputSongsDir))
        {
            if (!IsSupported(songPath)) continue;

            Button button = Instantiate(songButtonPrefab, inputSongsContent);
            button.GetComponentInChildren<TMP_Text>().text = Path.GetFileNameWithoutExtension(songPath);
            button.onClick.AddListener(() => OnGenerateClicked(songPath));
        }
    }

    void OnSongClicked(string chartPath, string songPath)
    {
        SongSelection.SongPath = songPath;
        SongSelection.ChartPath = chartPath;
        SceneManager.LoadScene("Game");
    }

    void OnGenerateClicked(string songPath)
    {
        modelInputSelection.SongPath = songPath;
        PythonWrapper.callModel();
        RefreshGeneratedList();
    }

    string FindSongAudio(string folder, string chartPath)
    {
        // song.ogg / song.mp3 / song.wav in the chart's folder
        foreach (string ext in SupportedExtensions)
        {
            string localSong = Path.Combine(folder, "song" + ext);
            if (File.Exists(localSong)) return localSong;
        }

        // otherwise the chart's MusicStream line, if it's a supported type
        foreach (string rawLine in File.ReadLines(chartPath))
        {
            string line = rawLine.Trim();
            if (line.StartsWith("MusicStream"))
            {
                string path = line.Split('=')[1].Trim().Trim('"');
                if (File.Exists(path) && IsSupported(path)) return path;
            }
        }
        return null;
    }

    bool IsSupported(string path)
    {
        string ext = Path.GetExtension(path).ToLower();
        return System.Array.IndexOf(SupportedExtensions, ext) >= 0;
    }


    // Start is called before the first frame update
    void Start()
    {
        RefreshGeneratedList();
        RefreshInputSongList();
    }
    
}
