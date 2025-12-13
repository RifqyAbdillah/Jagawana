using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class HunterHealth : MonoBehaviour
{
    [SerializeField] private HealthBar healthBar;
    public float maxHealth = 100f;
    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log("Hunter kena damage: " + damage + " | Sisa HP: " + currentHealth);

        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth); // Panggil SetHealth dengan nilai HP yang baru
        }
        if (currentHealth <= 0)
        {
            if (TaskManager.instance != null) TaskManager.instance.HunterShot();
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Hunter mati");
        
        // --- AMBIL LOGIKA PLAYERPREFS DARI HUNTER.CS.CAUGHT() ---
        
        // 1. Hitung halaman selanjutnya
        int levelSekarang = SceneManager.GetActiveScene().buildIndex;
        int levelSelanjutnya = levelSekarang + 1;

        // 2. Simpan NextLevel ke memori
        PlayerPrefs.SetInt("NextLevel", levelSelanjutnya);
        
        // -----------------------------------------------------------
        //Cursor.lockState = CursorLockMode.None;
        //Cursor.visible = true;
        // 3. Pindah ke Scene Game Win (index 3)
        //SceneManager.LoadScene(4);
        
        // Hancurkan objek (sebaiknya dilakukan setelah loadscene agar bersih)
        Destroy(gameObject); 
    }
}
