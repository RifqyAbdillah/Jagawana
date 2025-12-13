using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class AnimalCounter : MonoBehaviour
{
    public TextMeshProUGUI animalCountText;
    private int animalCount;
    // Start is called before the first frame update
    void Start()
    {
        animalCount = CountAnimals();
        UpdateAnimalCountUI();   
    }

    // Update is called once per frame
    void Update()
    {
        animalCount = CountAnimals();
        UpdateAnimalCountUI();

        if (animalCount <= 0)
        {
            // Opsional: Unlock kursor agar bisa klik tombol di menu Game Over
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Pindah ke scene Game Over
            SceneManager.LoadScene("GameOver");
        }
    }

    int CountAnimals()
    {
        return GameObject.FindGameObjectsWithTag("Animal").Length;
    }

    void UpdateAnimalCountUI()
    {
        animalCountText.text = "Hewan: " + animalCount.ToString();
    }
}
