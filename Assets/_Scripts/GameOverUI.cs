using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public GameObject winPanel;
    public GameObject losePanel;
    public TextMeshProUGUI winTimeText;
    public TextMeshProUGUI loseTimeText;

    private bool alreadyShown = false;

    void Start()
    {
        alreadyShown = false;
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    void Update()
    {
        if (alreadyShown)
            return;

        if (!GameController.gameOver)
            return;

        alreadyShown = true;

        if (GameController.State == GameController.StateType.Won)
        {
            AudioManager.instance.PlayWin();
            winPanel.SetActive(true);
            winTimeText.text = $"Tempo final: {GameController.TimeElapsed:F2}s";
        }
        else if (GameController.State == GameController.StateType.Lost)
        {
            AudioManager.instance.PlayLose();
            losePanel.SetActive(true);
            loseTimeText.text = $"Tempo final: {GameController.TimeElapsed:F2}s";
        }
    }
}