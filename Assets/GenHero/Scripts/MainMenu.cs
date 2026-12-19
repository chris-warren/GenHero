using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds two song lists, songs that can be played and songs that can have charts generated for.
/// </summary>
public class MainMenu : MonoBehaviour
{

    /// <summary>
    /// Folder of generated charts.
    /// </summary>
    string generatedChartsDir;
    /// <summary>
    /// Folder of audio files to use for chart generation and gameplay.
    /// </summary>
    string inputSongsDir;

    /// <summary>
    /// Parent object for playable song buttons.
    /// </summary>
    public Transform generatedListContent;
    /// <summary>
    /// Button prefab used for both song lists.
    /// </summary>
    public Button songButtonPrefab;

    /// <summary>
    /// Parent object for the generate buttons.
    /// </summary>
    public Transform inputSongsContent;

    /// <summary>
    /// Audio types that unity can load.
    /// </summary>
    private string[] SupportedExtensions = { ".ogg", ".mp3", ".wav" };
    /// <summary>
    /// True while a chart is being generated, so only one generation runs at a time.
    /// </summary>
    bool generating = false;


    /// <summary>
    /// Rebuilds playable song list.
    /// </summary>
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

    /// <summary>
    /// Rebuilds list of songs available for chart generation.
    /// </summary>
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
            button.onClick.AddListener(() => OnGenerateClicked(songPath, button));
        }
    }

    /// <summary>
    /// Stores the chart and audio paths in SongSelection and loads game scene.
    /// </summary>
    /// <param name="chartPath">Path to chart file.</param>
    /// <param name="songPath">Path to audio file.</param>
    void OnSongClicked(string chartPath, string songPath)
    {
        SongSelection.SongPath = songPath;
        SongSelection.ChartPath = chartPath;
        SceneManager.LoadScene("Game");
    }

    /// <summary>
    /// Stores the audio path for chart generation and starts generating in the background.
    /// </summary>
    /// <param name="songPath">Path to audio file.</param>
    /// <param name="button">Button that was clicked, shows that generation is running.</param>
    void OnGenerateClicked(string songPath, Button button)
    {
        // only one chart at a time, two models at once can run out of GPU memory
        if (generating) return;
        generating = true;

        button.GetComponentInChildren<TMP_Text>().text = "Generating...";
        modelInputSelection.SongPath = songPath;
        StartCoroutine(GenerateChart());
    }

    /// <summary>
    /// Waits for the Python process to finish without freezing Unity, then refreshes both song lists.
    /// </summary>
    IEnumerator GenerateChart()
    {
        System.Diagnostics.Process process = PythonWrapper.callModel();

        // check once per frame until python has finished
        while (!process.HasExited)
        {
            yield return null;
        }

        if (process.ExitCode != 0)
        {
            Debug.LogError($"Chart generation failed (exit code {process.ExitCode})");
        }
        generating = false;
        RefreshGeneratedList();
        // resets the "Generating..." button text
        RefreshInputSongList();
    }

    /// <summary>
    /// Finds the audio for a given chart folder.
    /// </summary>
    /// <param name="folder">Chart folder path.</param>
    /// <param name="chartPath">Chart file path.</param>
    /// <returns>Path to audio file.</returns>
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
                // strip "MusicStream = " from line
                string path = line.Split('=')[1].Trim().Trim('"');
                if (File.Exists(path) && IsSupported(path)) return path;
            }
        }
        return null;
    }

    /// <summary>
    /// True if file extension is in SupportedExtensions.
    /// </summary>
    /// <param name="path">Audio file path.</param>
    /// <returns>True if extension is supported.</returns>
    bool IsSupported(string path)
    {
        string ext = Path.GetExtension(path).ToLower();
        return System.Array.IndexOf(SupportedExtensions, ext) >= 0;
    }

    /// <summary>
    /// Builds both lists when the menu opens.
    /// </summary>
    void Start()
    {
        PythonWrapper.setupEnvironment();

        // Application.dataPath is the Assets folder, its parent is the repo root
        string repoRoot = Directory.GetParent(Application.dataPath).FullName;
        generatedChartsDir = Path.Combine(repoRoot, "GeneratedCharts");
        inputSongsDir = Path.Combine(repoRoot, "Songs");

        // Create the folders on first run, Songs/ is not in the repo
        Directory.CreateDirectory(generatedChartsDir);
        Directory.CreateDirectory(inputSongsDir);

        RefreshGeneratedList();
        RefreshInputSongList();
    }
    
}
