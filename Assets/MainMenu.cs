using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Nama warung (opsional)")]
    [SerializeField] private bool askShopName = true;      // false = START langsung ke gameplay
    [SerializeField] private GameObject namePanel;
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_Text errorText;
    [SerializeField] private Button confirmNameButton;
    [SerializeField] private Button cancelNameButton;

    [Header("Keluar (opsional)")]
    [SerializeField] private GameObject exitConfirmPanel;  // kosongkan = EXIT langsung keluar
    [SerializeField] private Button exitYesButton;
    [SerializeField] private Button exitNoButton;

    [Header("Scene")]
    [SerializeField] private string gameplaySceneName = "Gameplay";

    void Start()
    {
        Time.timeScale = 1f;

        if (namePanel != null)
        {
            namePanel.SetActive(false);
            if (confirmNameButton != null) confirmNameButton.onClick.AddListener(OnConfirmName);
            if (cancelNameButton != null) cancelNameButton.onClick.AddListener(() => namePanel.SetActive(false));
            if (nameInput != null && errorText != null)
                nameInput.onValueChanged.AddListener(_ => errorText.text = "");
        }

        if (exitConfirmPanel != null)
        {
            exitConfirmPanel.SetActive(false);
            if (exitYesButton != null) exitYesButton.onClick.AddListener(Quit);
            if (exitNoButton != null) exitNoButton.onClick.AddListener(() => exitConfirmPanel.SetActive(false));
        }
    }

    void Update()
    {
        // Esc menutup panel yang sedang terbuka
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (namePanel != null && namePanel.activeSelf) namePanel.SetActive(false);
        else if (exitConfirmPanel != null && exitConfirmPanel.activeSelf) exitConfirmPanel.SetActive(false);
    }

    // ---------- START (hubungkan ke On Click () SpriteButton START) ----------
    public void OnStartClicked()
    {
        if (askShopName && namePanel != null)
        {
            if (errorText != null) errorText.text = "";
            namePanel.SetActive(true);
            if (nameInput != null) nameInput.ActivateInputField();
        }
        else BeginGame();
    }

    void OnConfirmName()
    {
        try
        {
            if (nameInput == null)
            {
                BeginGame();
                return;
            }

            PlayerPrefs.SetString("warung", Validate(nameInput.text));
            BeginGame();
        }
        catch (ArgumentException e)
        {
            if (errorText != null) errorText.text = e.Message;
        }
    }

    static string Validate(string input)
    {
        string n = input.Trim();
        if (n.Length == 0)
            throw new ArgumentException("Nama warung tidak boleh kosong.");
        if (n.Length < 3 || n.Length > 20)
            throw new ArgumentException("Nama warung harus 3 sampai 20 karakter.");
        if (!Regex.IsMatch(n, @"^[A-Za-z0-9 ]+$"))
            throw new ArgumentException("Hanya boleh huruf, angka, dan spasi.");
        return n;
    }

    void BeginGame()
    {
        GameManager.NewGame();                              // hari 1, uang 0
        SceneManager.LoadScene(gameplaySceneName);
    }

    // ---------- EXIT (hubungkan ke On Click () SpriteButton EXIT) ----------
    public void OnExitClicked()
    {
        if (exitConfirmPanel != null) exitConfirmPanel.SetActive(true);
        else Quit();
    }
    public void CloseExitConfirm()
    {
        if (exitConfirmPanel != null)
            exitConfirmPanel.SetActive(false);
    }

    public void Quit()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;    // di editor: hentikan Play
    #else
        Application.Quit();
    #endif
    }
}