using UnityEngine;
using UnityEngine.SceneManagement;

public class WinTrigger : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;

    [Header("Audio")]
    [SerializeField] private AudioClip winSound;
    [SerializeField, Range(0f, 1f)] private float winVolume = 0.8f;

    private AudioSource audioSource;
    private bool won;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (won || !other.CompareTag("Player")) return;
        won = true;

        // Stop the player from moving
        PlayerPlatformerController player = other.GetComponent<PlayerPlatformerController>();
        if (player != null) player.enabled = false;

        if (winSound != null && audioSource != null)
            audioSource.PlayOneShot(winSound, winVolume);

        winPanel.SetActive(true);
    }

    // Hook this to the Play Again button
    public void PlayAgain()
    {
        DeathCounter.deaths = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}