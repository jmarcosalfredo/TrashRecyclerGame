using UnityEngine;
using UnityEngine.UI;

public class MuteButton : MonoBehaviour
{
    [SerializeField] private Image buttonImage;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    void Start()
    {
        if (AudioManager.Instance != null)
            buttonImage.sprite = AudioManager.Instance.IsMuted ? soundOffSprite : soundOnSprite;
    }

    public void Toggle()
    {
        AudioManager.Instance?.ToggleMute();
        bool muted = AudioManager.Instance != null && AudioManager.Instance.IsMuted;
        buttonImage.sprite = muted ? soundOffSprite : soundOnSprite;
    }
}