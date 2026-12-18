using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DaySign : MonoBehaviour
{
    SpriteRenderer sr;

    void Awake() => sr = GetComponent<SpriteRenderer>();

    // Panggil fungsi ini dari GameManager saat DayConfig dimuat
    public void SetDay(DayConfig config)
    {
        if (config == null || config.daySignSprite == null)
        {
            gameObject.SetActive(false); // sembunyikan kalau hari ini belum ada gambarnya
            return;
        }

        gameObject.SetActive(true);
        sr.sprite = config.daySignSprite;
    }
}