using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    public GameObject gameOverCanvas;
    public AudioSource audioSource;
    public AudioClip gameOverClip;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        gameOverCanvas.SetActive(false);
    }

    public void ShowGameOver()
    {
        Time.timeScale = 0f;
        gameOverCanvas.SetActive(true);

        if (audioSource != null && gameOverClip != null)
            audioSource.PlayOneShot(gameOverClip);
    }
}
