using UnityEngine;
using UnityEngine.SceneManagement;

public class TabletMenu : MonoBehaviour
{
    [SerializeField] private GameObject tabletPanel;   // tarik objek TabletwithoutExit_0
    [SerializeField] private bool pauseWhenOpen = true;
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string endDayScene = "";

    public void OpenTablet()
    {
        if (tabletPanel != null) tabletPanel.SetActive(true);
        if (pauseWhenOpen) Time.timeScale = 0f;
    }

    void Start()
{
    if (tabletPanel != null)
        tabletPanel.SetActive(false);
}
    public void CloseTablet()
    {
        if (tabletPanel != null) tabletPanel.SetActive(false);
        if (pauseWhenOpen) Time.timeScale = 1f;
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void EndDay()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(endDayScene))
            SceneManager.LoadScene(endDayScene);
    }
}