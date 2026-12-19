using UnityEngine;
using UnityEngine.SceneManagement;

public class TabletMenu : MonoBehaviour
{
    [SerializeField] private GameObject tabletPanel;   // tarik objek TabletwithoutExit_0
    [SerializeField] private EndDayPanel endDayPanel;
    [SerializeField] private bool pauseWhenOpen = true;
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string characterCustomizationScene = "CharacterCustomizer";

    public void OpenTablet()
    {
        if (tabletPanel != null) tabletPanel.SetActive(true);
        if (pauseWhenOpen) Time.timeScale = 0f;
    }

    void Start()
    {
        bool shouldOpenTablet = PlayerPrefs.GetInt("OpenTabletOnLoad", 0) == 1;

        if (shouldOpenTablet)
        {
            PlayerPrefs.DeleteKey("OpenTabletOnLoad");
            OpenTablet();
        }
        else if (tabletPanel != null)
        {
            tabletPanel.SetActive(false);
        }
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
        if (tabletPanel != null) tabletPanel.SetActive(false);

        if (GameManager.Instance != null)
        {
            // Pastikan EndDay() di GameManager.cs diubah jadi public void EndDay()
            GameManager.Instance.EndDay();
        }
        else if (endDayPanel != null)
        {
            Time.timeScale = 0f;
            endDayPanel.ShowPanel();
        }
    }

    public void OpenCharacterCustomization()
    {
        Debug.Log($"[TabletMenu] Load scene: {characterCustomizationScene}");
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(characterCustomizationScene))
            SceneManager.LoadScene(characterCustomizationScene);
    }
}