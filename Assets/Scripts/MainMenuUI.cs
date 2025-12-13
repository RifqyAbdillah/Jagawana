using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject welcomePanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject fadeOut;
    [SerializeField] private float transitionDuration = 1f; // Sesuaikan dengan panjang animasi Anda

    void Start()
    {
        Time.timeScale = 1;
        
        // Pastikan objek fadeOut mati saat game mulai (opsional, biar aman)
        if (fadeOut != null) fadeOut.SetActive(false);
        if (welcomePanel != null) welcomePanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void StartGameButton()
    {
        // Panggil Coroutine alih-alih LoadScene langsung
        if (welcomePanel != null) 
            welcomePanel.SetActive(true);
        
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
        
    }
    public void ConfirmStart()
    {
        if (welcomePanel != null)
        {
            welcomePanel.SetActive(false);    
        }
        
        PlayerPrefs.SetInt("NextLevel", 1);
        PlayerPrefs.Save();
        StartCoroutine(PlayTransitionAndLoad());
    }

    // Fungsi khusus untuk menunggu
    IEnumerator PlayTransitionAndLoad()
    {
        // 1. Nyalakan animasi Fade Out
        if (fadeOut != null) 
            fadeOut.SetActive(true);

        // 2. Tunggu selama durasi animasi (misal 1 detik)
        // Kode akan berhenti di sini dan tidak lanjut ke bawah sampai waktu habis
        yield return new WaitForSeconds(transitionDuration);

        // 3. Setelah menunggu, baru Load Scene
        SceneManager.LoadScene("LevelTransition");
    }

    public void ExitGameButton()
    {
        Application.Quit();
    }
}