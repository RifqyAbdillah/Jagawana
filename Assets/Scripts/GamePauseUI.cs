using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GamePauseUI : MonoBehaviour
{
    [SerializeField] private GameObject fadeOut;
    [SerializeField] private float transitionDuration = 1f;

    void Start()
    {
        // Jangan ubah timeScale di sini
        if(fadeOut != null) fadeOut.SetActive(false);
        
        Debug.Log("Pause Menu loaded.");
    }
    
    // Tombol LANJUTKAN / RESUME
    public void ResumeButton()
    {
        Debug.Log("Tombol Resume ditekan!");
        
        // 1. Cari script Player
        Player player = FindObjectOfType<Player>();
        
        if (player != null)
        {
            // 2. Panggil fungsi Resume di Player
            player.ResumeGame();
        }
        else
        {
            Debug.LogError("Player tidak ditemukan!");
        }

        // 3. Tutup Scene Pause saat ini
        SceneManager.UnloadSceneAsync(gameObject.scene);
    }
    
    // Tombol MAIN MENU
    public void MainMenuButton()
    {
        Debug.Log("Tombol Main Menu ditekan!");
        StartCoroutine(PlayTransitionAndLoad(0)); // Index 0 = Main Menu scene
    }

    IEnumerator PlayTransitionAndLoad(int sceneIndex)
    {
        if (fadeOut != null) 
            fadeOut.SetActive(true);

        // PENTING: Gunakan WaitForSecondsRealtime agar tidak terpengaruh timeScale
        yield return new WaitForSecondsRealtime(transitionDuration);

        // Load Scene baru
        SceneManager.LoadScene(sceneIndex);
    }

    // Tombol QUIT / EXIT
    public void ExitGameButton()
    {
        Debug.Log("Tombol Exit ditekan!");
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}