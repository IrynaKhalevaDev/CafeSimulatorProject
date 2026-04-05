using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public GameObject rulesPanel;
    public GameObject menuPanel;

    public void Play()
    {
        menuPanel.SetActive(false);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ShowRules()
    {
        rulesPanel.SetActive(true);
    }

    public void HideRules()
    {
        rulesPanel.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
