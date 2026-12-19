using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterCustomizer : MonoBehaviour
{
    [Header("Layer Karakter Preview")]
    public Image imgKulit;
    public Image imgMata;
    public Image imgHidung;
    public Image imgMulut;
    public Image imgCelana;
    public Image imgBaju;
    public Image imgRambut;

    [Header("UI Scroll View")]
    public Transform contentPanel;
    public GameObject itemButtonPrefab;

    [Header("Daftar Sprite (Tarik gambar ke sini)")]
    public Sprite[] listKulit;
    public Sprite[] listMata;
    public Sprite[] listHidung;
    public Sprite[] listMulut;
    public Sprite[] listCelana;
    public Sprite[] listBaju;
    public Sprite[] listRambut;

    [Header("Navigasi Balik")]
    public string gameplaySceneName = "GameplayScene";
    public const string PrefOpenTabletKey = "OpenTabletOnLoad";

    private bool isSaving;

    void Start()
    {
        // 1. Terapkan pilihan tersimpan dulu (kalau ada)
        LoadSavedSelection();

        // 2. Tampilkan kategori Baju sebagai default di scroll view
        TampilkanKategori(listBaju, imgBaju);
    }

    public void PilihKulit()  { TampilkanKategori(listKulit, imgKulit); }
    public void PilihMata()   { TampilkanKategori(listMata, imgMata); }
    public void PilihHidung() { TampilkanKategori(listHidung, imgHidung); }
    public void PilihMulut()  { TampilkanKategori(listMulut, imgMulut); }
    public void PilihCelana() { TampilkanKategori(listCelana, imgCelana); }
    public void PilihBaju()   { TampilkanKategori(listBaju, imgBaju); }
    public void PilihRambut() { TampilkanKategori(listRambut, imgRambut); }

    void TampilkanKategori(Sprite[] daftarSprite, Image targetLayer)
    {
        foreach (Transform child in contentPanel)
        {
            Destroy(child.gameObject);
        }

        if (daftarSprite == null || daftarSprite.Length == 0) return;

        foreach (Sprite sprite in daftarSprite)
        {
            GameObject tombolBaru = Instantiate(itemButtonPrefab, contentPanel);

            Image iconImage = tombolBaru.transform.Find("Icon")?.GetComponent<Image>();
            if (iconImage != null)
            {
                iconImage.sprite = sprite;
                iconImage.preserveAspect = true;
            }

            Button btn = tombolBaru.GetComponent<Button>();
            if (btn != null)
            {
                Sprite selectedSprite = sprite;
                btn.onClick.AddListener(() =>
                {
                    if (targetLayer != null)
                        targetLayer.sprite = selectedSprite;
                });
            }
        }
    }

    public void SaveAndBackToTablet()
    {
        if (isSaving) return;
        isSaving = true;

        SaveSelection();
        PlayerPrefs.SetInt(PrefOpenTabletKey, 1);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(gameplaySceneName))
            SceneManager.LoadScene(gameplaySceneName);
    }

    public void SaveSelection()
    {
        SaveLayerIndex("CharIdx_Kulit",  imgKulit,  listKulit);
        SaveLayerIndex("CharIdx_Mata",   imgMata,   listMata);
        SaveLayerIndex("CharIdx_Hidung", imgHidung, listHidung);
        SaveLayerIndex("CharIdx_Mulut",  imgMulut,  listMulut);
        SaveLayerIndex("CharIdx_Celana", imgCelana, listCelana);
        SaveLayerIndex("CharIdx_Baju",   imgBaju,   listBaju);
        SaveLayerIndex("CharIdx_Rambut", imgRambut, listRambut);
    }

    public void LoadSavedSelection()
    {
        LoadLayerIndex("CharIdx_Kulit",  imgKulit,  listKulit);
        LoadLayerIndex("CharIdx_Mata",   imgMata,   listMata);
        LoadLayerIndex("CharIdx_Hidung", imgHidung, listHidung);
        LoadLayerIndex("CharIdx_Mulut",  imgMulut,  listMulut);
        LoadLayerIndex("CharIdx_Celana", imgCelana, listCelana);
        LoadLayerIndex("CharIdx_Baju",   imgBaju,   listBaju);
        LoadLayerIndex("CharIdx_Rambut", imgRambut, listRambut);
    }

    void SaveLayerIndex(string key, Image img, Sprite[] list)
    {
        if (img == null || img.sprite == null || list == null || list.Length == 0) return;

        int index = System.Array.IndexOf(list, img.sprite);
        if (index >= 0)
            PlayerPrefs.SetInt(key, index);
    }

    void LoadLayerIndex(string key, Image img, Sprite[] list)
    {
        if (img == null || list == null || list.Length == 0) return;
        if (!PlayerPrefs.HasKey(key)) return;

        int index = PlayerPrefs.GetInt(key, -1);
        if (index >= 0 && index < list.Length && list[index] != null)
            img.sprite = list[index];
    }
}