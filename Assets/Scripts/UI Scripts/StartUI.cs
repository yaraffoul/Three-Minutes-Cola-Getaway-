// StartScreenButtons.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button howToPlayButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button creditsButton;

    private void Start()
    {
        playButton.onClick.AddListener(PlayGame);
        howToPlayButton.onClick.AddListener(HowToPlay);
        quitButton.onClick.AddListener(QuitGame);
        creditsButton.onClick.AddListener(ShowCredits);
    }

    private void PlayGame()
    {
        SceneManager.LoadScene("Sample Scene");
    }

    private void HowToPlay()
    {
        SceneManager.LoadScene("How To Play");
    }

    private void ShowCredits()
    {
        SceneManager.LoadScene("Credits Scene");
    }
    
    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif !UNITY_WEBGL
        Application.Quit();
#endif
    }
}