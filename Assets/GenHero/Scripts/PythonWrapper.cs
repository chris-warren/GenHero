using System.Diagnostics;
using System.IO;
using UnityEngine;
using Debug = UnityEngine.Debug;

/// <summary>
/// Runs the Python chart generator with the settings from modelInputSelection.
/// </summary>
public class PythonWrapper : MonoBehaviour
{

    /// <summary>
    /// Returns the command used to launch Python on this OS.
    /// </summary>
    /// <returns>Name of Python command.</returns>
    static string PythonExe()
    {
        if (Application.platform == RuntimePlatform.WindowsEditor) return "py";
        return "python3";
    }

    /// <summary>
    /// Starts chart generation based on the arguments stored in modelInputSelection.
    /// This function returns immediately, check HasExited on the process to see when generation has finished.
    /// </summary>
    /// <returns>The running Python process.</returns>
    public static Process callModel()
    {
        // Python scripts live inside the package in GenHero/Python
        string script = Path.Combine(Application.dataPath, "GenHero", "Python", "genhero_chart.py");
        string songPath = modelInputSelection.SongPath;
        string temperature = modelInputSelection.Temperature;
        string repPenalty = modelInputSelection.RepPenalty;
        string repWindow = modelInputSelection.RepWindow;
        string stemType = modelInputSelection.StemTypes[modelInputSelection.StemTypeSelection];
        string difficulty = modelInputSelection.Difficulty;

        var process = new Process();
        // System python, found on the PATH
        process.StartInfo.FileName = PythonExe();
        // Set chart generation arguments
        process.StartInfo.Arguments = $"\"{script}\" --input \"{songPath}\" --temperature {temperature} --rep-penalty {repPenalty} --rep-window {repWindow} --stem {stemType} --difficulty {difficulty}";
        process.StartInfo.UseShellExecute = false;
        process.Start();
        return process;
    }

    /// <summary>
    /// Sets up the Python environment without generating a chart.
    /// Waits for Python to finish, this takes several minutes on the first run and is near instant afterwards.
    /// </summary>
    /// <returns>True if exited with code 0, false otherwise.</returns>
    public static bool setupEnvironment()
    {
        string script = Path.Combine(Application.dataPath, "GenHero", "Python", "genhero_chart.py");

        var process = new Process();
        process.StartInfo.FileName = PythonExe();
        process.StartInfo.Arguments = $"\"{script}\" --setup-only";
        process.StartInfo.UseShellExecute = false;
        process.Start();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            Debug.LogError($"Python setup failed (exit code {process.ExitCode})");
            return false;
        }
        return true;
    }
}