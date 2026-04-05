using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float gameTime = 180f;
    private float timer;

    public GameOverUI gameOverUI;
    public TextMeshProUGUI timerText;

    void Start()
    {
        timer = gameTime;
        UpdateTimerUI();
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            timer = 0f;

            if (PollutionSystem.Instance.pollution <= 0f)
            {
                gameOverUI.ShowWin();
            }
            else
            {
                gameOverUI.ShowLose();
            }

            enabled = false;
        }

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        int totalSeconds = Mathf.CeilToInt(timer);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}
