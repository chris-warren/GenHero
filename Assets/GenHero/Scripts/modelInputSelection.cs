/// <summary>
/// Holds the chart generation settings chosen in the main menu. PythonWrapper reads these to build the python command.
/// </summary>
public static class modelInputSelection
{
    /// <summary>
    /// Path to the audio file to be used for chart generation.
    /// </summary>
    public static string SongPath;
    /// <summary>
    /// Sampling temperature to be passed to the model.
    /// </summary>
    public static string Temperature = "0.8";
    /// <summary>
    /// Repetition penalty passed to the model. Higher values make the model less likely to repeat recent notes, 0 turns it off.
    /// </summary>
    public static string RepPenalty = "2.0";
    /// <summary>
    /// How many seconds back the repetition penalty looks for recently played notes.
    /// </summary>
    public static string RepWindow = "4.0";
    /// <summary>
    /// Stem separation settings used for input preprocessing.
    /// </summary>
    public static string[] StemTypes = {"full", "no_vocals", "no_drums", "no_vocals_no_drums"};
    /// <summary>
    /// Index of the selected StemTypes setting.
    /// </summary>
    public static int StemTypeSelection;
    /// <summary>
    /// Selected difficulty to be used for difficulty reduction: easy, medium, hard or expert.
    /// </summary>
    public static string Difficulty = "expert";
}