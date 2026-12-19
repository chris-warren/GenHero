using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Shows the final score when the song ends and returns to the main menu.
/// </summary>
public class ResultsMenu : MonoBehaviour
{
    /// <summary>
    /// Result panel UI hidden during gameplay.
    /// </summary>
    public GameObject resultsPanel;
    /// <summary>
    /// Text on the result panel.
    /// </summary>
    public TMP_Text resultsScoreText;
    /// <summary>
    /// Text object to display score.
    /// </summary>
    public GameObject scoreText;

    /// <summary>
    /// Called by audioPlayer when song ends, shows results panel.
    /// </summary>
    /// <param name="score">Score to be displayed.</param>
    public void Show(int score)
    {
        resultsScoreText.text = $"Score: {score}";
        resultsPanel.SetActive(true);
        scoreText.SetActive(false);
    }

    /// <summary>
    /// Loads the main menu scene.
    /// </summary>
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}