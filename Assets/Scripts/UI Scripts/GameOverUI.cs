// GameOverButtons.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button howToPlayButton;
    [SerializeField] private Button quitButton;

    [SerializeField] private TextMeshProUGUI scoreText;

    private void Start()
    {
        playButton.onClick.AddListener(PlayGame);
        howToPlayButton.onClick.AddListener(HowToPlay);
        quitButton.onClick.AddListener(QuitGame);
        //DisplayScore(GameManager.Instance.FinalScore);
    }

    private void PlayGame()
    {
        SceneManager.LoadScene("Sample Scene");
    }

    private void HowToPlay()
    {
        SceneManager.LoadScene("How To Play");
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif !UNITY_WEBGL
        Application.Quit();
#endif
    }

    public void DisplayScore(int totalScore)
    {
    }
}