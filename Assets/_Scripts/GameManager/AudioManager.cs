using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private AudioClip gainClip;
    [SerializeField] private AudioClip loseClip;

    public bool IsMuted { get; private set; } = false;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource.clip = bgmClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlayGain() => sfxSource.PlayOneShot(gainClip);
    public void PlayLose() => sfxSource.PlayOneShot(loseClip);

    public void ToggleMute()
    {
        IsMuted = !IsMuted;
        AudioListener.volume = IsMuted ? 0f : 1f;
    }
}