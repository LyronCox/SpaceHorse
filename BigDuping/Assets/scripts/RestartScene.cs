using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartLevel : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField, Range(0f, 1f)] private float deathVolume = 0.8f;

    [Header("Restart")]
    [SerializeField] private float restartDelay = 0.6f;

    private AudioSource audioSource;
    private bool triggered;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player")) return;
        triggered = true;

        DeathCounter.deaths++;   // ADDED

        // Freeze the player so they can't keep moving while the sound plays
        PlayerPlatformerController player = other.GetComponent<PlayerPlatformerController>();
        if (player != null) player.enabled = false;

        if (deathSound != null && audioSource != null)
            audioSource.PlayOneShot(deathSound, deathVolume);

        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(restartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}