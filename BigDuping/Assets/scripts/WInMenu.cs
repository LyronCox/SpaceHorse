using UnityEngine;
using UnityEngine.SceneManagement;

public class WinMenu : MonoBehaviour
{
    public void PlayAgain()
    {
        Time.timeScale = 1f;
        DeathCounter.deaths = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}