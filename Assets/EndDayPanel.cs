using TMPro;
using UnityEngine;

public class EndDayPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;          // Tablet (END DAY)
    [SerializeField] private TMP_Text dayTitleText;         // opsional: "DAY 1"
    [SerializeField] private TMP_Text moneyTodayText;       // pendapatan hari ini
    [SerializeField] private TMP_Text totalMoneyText;       // total uang setelah ditambah hari ini
    [SerializeField] private GameObject nextDayButtonObj;     // sembunyikan kalau IsLastDay
    [SerializeField] private GameObject backToMenuButtonObj; // tampilkan saat IsLastDay
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    void OnEnable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnDayEnded += ShowPanel;
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnDayEnded -= ShowPanel;
    }

    void Start()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    // Bisa juga dipanggil dari tombol END DAY di tablet kalau mau paksa sudahi hari
    public void ShowPanel()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        if (dayTitleText != null)
            dayTitleText.text = $"DAY {GameManager.CurrentDay}";

        if (moneyTodayText != null)
            moneyTodayText.text = $"Hari Ini: Rp {gm.MoneyToday:N0}";

        if (totalMoneyText != null)
            totalMoneyText.text = $"Total: Rp {GameManager.TotalMoney:N0}";

        if (nextDayButtonObj != null)
            nextDayButtonObj.SetActive(!gm.IsLastDay);

        if (panelRoot != null)
            panelRoot.SetActive(true);
            
        if (nextDayButtonObj != null)
            nextDayButtonObj.SetActive(!gm.IsLastDay);

        if (backToMenuButtonObj != null)
            backToMenuButtonObj.SetActive(gm.IsLastDay);
    }

    // Hubungkan ke On Click () tombol NEXT DAY
    public void OnNextDayClicked()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.NextDay();
    }
}