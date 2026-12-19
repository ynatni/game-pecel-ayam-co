using TMPro;
using UnityEngine;

public class MoneyHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private string prefix = "Rp ";
    [SerializeField] private bool showTotalIncludingToday = false;

    GameManager gm;

    void OnEnable()
    {
        gm = GameManager.Instance;
        if (gm == null) return;

        gm.OnMoneyChanged += HandleMoneyChanged;
        Refresh(GameManager.TotalMoney);
    }

    void OnDisable()
    {
        if (gm != null)
            gm.OnMoneyChanged -= HandleMoneyChanged;
    }

    void HandleMoneyChanged(int moneyToday, int totalWithToday)
    {
        int value = showTotalIncludingToday ? totalWithToday : moneyToday;
        if (moneyText != null)
            moneyText.text = $"{prefix}{value:N0}";
    }

    void Refresh(int totalMoney)
    {
        if (moneyText == null) return;
        int value = showTotalIncludingToday ? totalMoney : 0;
        moneyText.text = $"{prefix}{value:N0}";
    }
}