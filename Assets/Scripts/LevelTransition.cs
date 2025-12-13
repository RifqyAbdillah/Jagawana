using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class LevelTransition : MonoBehaviour
{
    [Header("Pengaturan")]
    [SerializeField] private float fadeDuration = 1f; 
    
    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        
        // Pastikan layar gelap total saat scene baru mulai dimuat
        canvasGroup.alpha = 1f; 
        canvasGroup.blocksRaycasts = true; // Blokir klik saat transisi
    }

    void Start()
    {
        // Otomatis Fade In saat scene dimulai
        StartCoroutine(Fade(1f, 0f));
    }

    // Fungsi Publik untuk dipanggil oleh Tombol atau Script lain
    public void LoadScene(string sceneName)
    {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    // Overload fungsi untuk Index (jika pakai nomor level)
    public void LoadScene(int sceneIndex)
    {
        StartCoroutine(FadeOutAndLoad(sceneIndex));
    }

    // Logika Fade In/Out
    IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float timer = 0f;
        
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, timer / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = endAlpha;

        // Jika sudah bening (Fade In selesai), izinkan klik mouse lagi
        if (endAlpha == 0f)
        {
            canvasGroup.blocksRaycasts = false;
        }
    }

    // Logika Fade Out -> Pindah Scene (String)
    IEnumerator FadeOutAndLoad(string sceneName)
    {
        canvasGroup.blocksRaycasts = true; // Blokir klik agar tidak spam tombol
        yield return StartCoroutine(Fade(0f, 1f)); // Tunggu layar gelap
        SceneManager.LoadScene(sceneName); // Pindah
    }

    // Logika Fade Out -> Pindah Scene (Index)
    IEnumerator FadeOutAndLoad(int sceneIndex)
    {
        canvasGroup.blocksRaycasts = true;
        yield return StartCoroutine(Fade(0f, 1f));
        SceneManager.LoadScene(sceneIndex);
    }
}