using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Adds a GenHero menu to the Unity editor menu bar.
/// </summary>
public static class GenHeroMenu
{
    /// <summary>
    /// Sets up the Python environment without entering play mode.
    /// The editor will freeze until setup is done, this can take several minutes on the first run.
    /// </summary>
    [MenuItem("GenHero/Set Up Python Environment")]
    static void SetUpPythonEnvironment()
    {
        Debug.Log("Setting up the GenHero Python environment...");
        if (PythonWrapper.setupEnvironment())
        {
            Debug.Log("GenHero Python environment is ready.");
        }
    }

    /// <summary>
    /// Opens the folder that generated charts are saved to.
    /// </summary>
    [MenuItem("GenHero/Open Generated Charts Folder")]
    static void OpenGeneratedChartsFolder()
    {
        // Application.dataPath is the Assets folder, its parent is the project root
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string chartsDir = Path.Combine(projectRoot, "GeneratedCharts");
        Directory.CreateDirectory(chartsDir);
        EditorUtility.RevealInFinder(chartsDir);
    }

    /// <summary>
    /// Opens the folder that songs for chart generation are placed in.
    /// </summary>
    [MenuItem("GenHero/Open Songs Folder")]
    static void OpenSongsFolder()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string songsDir = Path.Combine(projectRoot, "Songs");
        Directory.CreateDirectory(songsDir);
        EditorUtility.RevealInFinder(songsDir);
    }
}
