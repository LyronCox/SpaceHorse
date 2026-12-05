using UnityEngine;
using TMPro;

public class DeathCounter : MonoBehaviour
{
    public static int deaths;
    private TextMeshProUGUI label;

    private void Awake()
    {
        label = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        label.text = "Deaths: " + deaths;
    }
}