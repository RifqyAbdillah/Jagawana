using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameWinUI : MonoBehaviour
{
    [SerializeField] private GameObject fadeOut;
    [SerializeField] private float transitionDuration = 1f;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;

        if(fadeOut != null) fadeOut.SetActive(false);
    }
    
    public void MainMenuButton()
    {
        StartCoroutine(PlayTransitionAndLoad(0));
    }

    IEnumerator PlayTransitionAndLoad(int sceneIndex)
    {
        // 1. Nyalakan animasi Fade Out
        if (fadeOut != null) 
            fadeOut.SetActive(true);

        // 2. Tunggu selama durasi animasi (misal 1 detik)
        // Kode akan berhenti di sini dan tidak lanjut ke bawah sampai waktu habis
        yield return new WaitForSeconds(transitionDuration);

        // 3. Setelah menunggu, baru Load Scene
        SceneManager.LoadScene(sceneIndex);
    }

    public void ExitGameButton()
    {
        Application.Quit();
    }
}
