using System.Diagnostics;
using System.IO;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class PythonWrapper : MonoBehaviour
{
    public static bool callModel()
    {
        string repoRoot = Directory.GetParent(Application.dataPath).FullName;
        string script = Path.Combine(repoRoot, "python", "genhero_chart.py");
        string songPath = modelInputSelection.SongPath;
        string temperature = modelInputSelection.Temperature;
        string stemType = modelInputSelection.StemTypes[modelInputSelection.StemTypeSelection];
        string difficulty = modelInputSelection.Difficulty;

        var process = new Process();
        process.StartInfo.FileName = "/usr/bin/python3";
        process.StartInfo.Arguments = $"\"{script}\" --input \"{songPath}\" --temperature {temperature} --stem {stemType} --difficulty {difficulty}";
        process.StartInfo.UseShellExecute = false;
        process.Start();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            Debug.LogError($"Chart generation failed (exit code {process.ExitCode})");
            return false;
        }
        return true;
    }
}