using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TaskManager : MonoBehaviour
{
    public static TaskManager instance;

    [Header("UI Reference")]
    public TextMeshProUGUI taskListText;

    public bool isLastLevel = false;

    [Header("Win Settings")]
    public string nextLevelScene = "LevelTransition";
    public string finalWinSceneName = "GameWin";

    // Data Internal
    private int totalHunters = 0;
    private int eliminatedHunters = 0; // Ganti nama jadi lebih general
    
    private int totalTraps = 0;
    private int clearedTraps = 0;

    void Awake()
    {
        instance = this;
    }

    public void RegisterHunter()
    {
        totalHunters++;
        UpdateUI();
    }

    public void RegisterTrap()
    {
        totalTraps++;
        UpdateUI();
    }

    // ===== METHOD BARU: General untuk semua jenis eliminasi =====
    public void HunterEliminated()
    {
        eliminatedHunters++;
        CheckWinCondition();
        UpdateUI();
        
        Debug.Log($"Hunter eliminated! Progress: {eliminatedHunters}/{totalHunters}");
    }

    // ===== METHOD LAMA (Optional - untuk backward compatibility) =====
    // Tetap bisa dipakai, tapi sekarang memanggil method general
    public void HunterCaught()
    {
        HunterEliminated();
    }

    // ===== METHOD BARU: Khusus untuk hunter yang ditembak =====
    public void HunterShot()
    {
        HunterEliminated();
    }

    public void TrapCleared()
    {
        clearedTraps++;
        CheckWinCondition();
        UpdateUI();
    }

    void UpdateUI()
    {
        string taskText = "TUGAS:\n";
        bool isAllComplete = true;

        // --- 1. Cek Misi Hunter ---
        int huntersLeft = totalHunters - eliminatedHunters;
        
        if (huntersLeft > 0)
        {
            taskText += $"- Eliminasi Pemburu ({eliminatedHunters}/{totalHunters})\n";
            isAllComplete = false;
        }
        else
        {
            taskText += $"<s><color=grey>- Eliminasi Pemburu ({eliminatedHunters}/{totalHunters})</color></s>\n";
        }

        // --- 2. Cek Misi Trap ---
        int trapsLeft = totalTraps - clearedTraps;
        
        if (trapsLeft > 0)
        {
            taskText += $"- Bersihkan Perangkap ({clearedTraps}/{totalTraps})\n";
            isAllComplete = false;
        }
        else
        {
            taskText += $"<s><color=grey>- Bersihkan Perangkap ({clearedTraps}/{totalTraps})</color></s>\n";
        }

        // --- 3. Tampilkan Status ---
        if (isAllComplete)
        {
            taskText += "\n<color=green>SEMUA MISI SELESAI!</color>";
        }

        taskListText.text = taskText;
    }

    void CheckWinCondition()
    {
        if (eliminatedHunters >= totalHunters && clearedTraps >= totalTraps)
        {
            Debug.Log("WIN: Semua tugas selesai!");

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (isLastLevel)
            {
                SceneManager.LoadScene(8);
            }
            else
            {
                int currentLevel = SceneManager.GetActiveScene().buildIndex;
                PlayerPrefs.SetInt("NextLevel", currentLevel + 1);
                PlayerPrefs.Save();

                SceneManager.LoadScene(10);
            }
        }
    }
}