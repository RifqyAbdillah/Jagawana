using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Wajib untuk pindah scene
using TMPro; // Wajib untuk TextMeshPro

public class GameTimer : MonoBehaviour
{
    [Header("Pengaturan Waktu")]
    [SerializeField] private float timeLimit = 60f; // Waktu dalam detik (misal 60)
    [SerializeField] private TextMeshProUGUI timerText; // Drag Text UI ke sini

    private float timeRemaining;
    private bool isTimerRunning = true;

    void Start()
    {
        timeRemaining = timeLimit;
    }

    void Update()
    {
        if (!isTimerRunning) return;

        // 1. Kurangi waktu
        timeRemaining -= Time.deltaTime;

        // 2. Cek apakah waktu sudah habis
        if (timeRemaining <= 0)
        {
            // Kunci waktu ke 0 agar tidak pernah negatif di UI
            timeRemaining = 0;
            isTimerRunning = false;
            
            // Update UI terakhir kali (menampilkan 00:00)
            UpdateTimerUI();
            
            // Langsung pindah scene
            GameOver();
        }
        else
        {
            // Jika belum habis, update UI seperti biasa
            UpdateTimerUI();
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            // Format tampilan Menit:Detik (01:30)
            float minutes = Mathf.FloorToInt(timeRemaining / 60);
            float seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            // Ubah warna jadi merah jika waktu kritis (< 10 detik)
            if (timeRemaining <= 10f)
            {
                timerText.color = Color.red;
            }
        }
    }

    void GameOver()
    {    
        // Buka kunci kursor agar bisa klik menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        int currentLevel = SceneManager.GetActiveScene().buildIndex;

        // 2. Simpan di memori dengan nama "LastLevel"
        PlayerPrefs.SetInt("LastLevel", currentLevel);
        PlayerPrefs.Save();

        // Pindah ke Scene Kalah
        SceneManager.LoadScene("GameOver");
    }
}