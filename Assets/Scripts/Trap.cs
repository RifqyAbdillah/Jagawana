using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trap : MonoBehaviour, ICatchable
{
    private bool isTriggered = false;
    private bool isCleared = false;
    public bool IsAlreadyCaught => isCleared;

    [Header("Damage Settings")]
    public float damagePerSecond = 5f;
    private bool hasTrapped = false;
    private Animal trappedAnimal;

    void Start()
    {
        if (TaskManager.instance != null)
        {
            TaskManager.instance.RegisterTrap();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isTriggered || isCleared || !other.CompareTag("Animal"))
        {
            return;
        }

        Animal animalAI = other.GetComponent<Animal>();

        if (animalAI != null)
        {
            Debug.Log(other.name + " menginjak perangkap!");
            
            // Panggil fungsi di Animal untuk berhenti
            animalAI.GetTrapped(); 
            
            // Simpan referensi (jika ingin logika damage nanti)
            trappedAnimal = animalAI;
            
            // Tandai trap sudah terpakai
            isTriggered = true;

            if (NotificationManager.instance != null)
            {
                // Menggunakan 'other.name' agar tahu hewan apa (misal: "Rusa(Clone)")
                // Kita ganti "(Clone)" biar rapi
                string animalName = other.name.Replace("(Clone)", "");
                NotificationManager.instance.ShowNotification($"{animalName} terkena perangkap!", Color.yellow);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!hasTrapped || trappedAnimal == null)
            return;

        if (other.GetComponent<Animal>() == trappedAnimal)
        {
            trappedAnimal.ReleaseFromTrap();
            trappedAnimal = null;
            hasTrapped = false;
        }
    }

    public void BeCaught()
    {
        if (isCleared) return;

        isCleared = true;
        Debug.Log("Trap dibersihkan player!");

        // 2. LAPOR KE MANAGER
        if (TaskManager.instance != null)
            TaskManager.instance.TrapCleared();

        // Hancurkan trap (visualisasi dibersihkan)
        Destroy(gameObject);
    }

}