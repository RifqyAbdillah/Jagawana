using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class AutoLevelLoader : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI levelText; 
    [SerializeField] private CanvasGroup blackPanel; // <-- Masukkan Panel Hitam di sini

    [Header("Settings")]
    [SerializeField] private float delayTime = 2f;   // Waktu baca teks
    [SerializeField] private float fadeDuration = 1f; // Kecepatan fade

    void Start()
    {
        // 1. Setup Data Level
        int nextLevel = PlayerPrefs.GetInt("NextLevel", 1);
        
        if (levelText != null)
        {
            levelText.text = "DAY " + nextLevel.ToString();
        }

        // 2. Pastikan layar gelap total saat mulai
        if (blackPanel != null)
        {
            blackPanel.alpha = 1f; 
        }

        // 3. Jalankan Urutan (Sequence)
        StartCoroutine(TransitionSequence(nextLevel));
    }

    IEnumerator TransitionSequence(int levelIndex)
    {
        // TAHAP 1: FADE IN (Hitam -> Bening)
        yield return StartCoroutine(Fade(1f, 0f));

        // TAHAP 2: TUNGGU (Baca Teks)
        yield return new WaitForSeconds(delayTime);

        // TAHAP 3: FADE OUT (Bening -> Hitam)
        yield return StartCoroutine(Fade(0f, 1f));

        // TAHAP 4: PINDAH LEVEL
        if (levelIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(levelIndex);
        }
        else
        {
            Debug.Log("Tamat! Kembali ke Menu.");
            SceneManager.LoadScene(0); 
        }
    }

    // Fungsi pembantu untuk mengubah alpha perlahan
    IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            if (blackPanel != null)
            {
                // Mengubah nilai alpha bertahap
                blackPanel.alpha = Mathf.Lerp(startAlpha, endAlpha, timer / fadeDuration);
            }
            yield return null;
        }
        
        // Pastikan nilai akhir tepat
        if (blackPanel != null) blackPanel.alpha = endAlpha;
    }
}