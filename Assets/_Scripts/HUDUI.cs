using UnityEngine;
using TMPro;

public class HUDUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    void Update()
    {
        scoreText.text = $"Score: {GameController.Score}";
        livesText.text = $"Vidas: {GameController.Lives}";
    }
}