using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject tutorialTooltip;

    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenTutorial()
    {
        tutorialTooltip.SetActive(true);
    }

    public void CloseTutorial()
    {
        tutorialTooltip.SetActive(false);
    }
}