using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    void Update()
    {
        if (GameController.gameOver)
            return;

        GameController.UpdateTime(Time.deltaTime);
        timerText.text = "Tempo: " + GameController.TimeElapsed.ToString("F2");
    }
}