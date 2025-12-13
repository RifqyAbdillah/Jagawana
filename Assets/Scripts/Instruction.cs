using UnityEngine;
using TMPro;
using System.Collections;

public class Instruction : MonoBehaviour
{
    public TextMeshProUGUI instructionText;  // Jika menggunakan TextMeshPro

    void Start()
    {
        instructionText.gameObject.SetActive(true);  // Pastikan teks muncul
    }
}
