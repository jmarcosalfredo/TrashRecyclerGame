using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPanel : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI finalScoreText;

    public void Show(int score)
    {
        gameObject.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + score;

    }
}