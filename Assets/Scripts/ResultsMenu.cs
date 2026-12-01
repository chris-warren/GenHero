using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultsMenu : MonoBehaviour
{
    public GameObject resultsPanel;
    public TMP_Text resultsScoreText;
    public GameObject scoreText;

    public void Show(int score)
    {
        resultsScoreText.text = $"Score: {score}";
        resultsPanel.SetActive(true);
        scoreText.SetActive(false);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}