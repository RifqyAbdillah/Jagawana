using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("Scene Settings")]
    // Pastikan nama ini sesuai dengan nama scene jembatan Anda
    [SerializeField] private string transitionSceneName = "LevelTransition"; 

    // (Opsional) Tetap simpan ini hanya untuk memastikan panel mati saat mulai
    [SerializeField] private GameObject fadeOut; 

    void Start()
    {
        Time.timeScale = 1; // Pastikan game jalan

        // Pastikan panel fade mati/hilang saat menu muncul
        if (fadeOut != null) fadeOut.SetActive(false);
    }

    public void RetryGameButton()
    {
        // 1. Ambil level terakhir tempat kita kalah
        int levelTerakhir = PlayerPrefs.GetInt("LastLevel", 1);

        // 2. Set "NextLevel" menjadi level terakhir tersebut.
        //    Ini PENTING: Agar script di scene 'LevelTransition' tahu
        //    bahwa dia harus menampilkan teks untuk level ini.
        PlayerPrefs.SetInt("NextLevel", levelTerakhir);
        PlayerPrefs.Save();

        // 3. LANGSUNG pindah ke Scene Transisi (Tanpa animasi fade out)
        SceneManager.LoadScene(transitionSceneName);
    }

    public void ExitGameButton()
    {
        Application.Quit();
    }
}