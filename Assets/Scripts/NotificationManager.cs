using System.Collections;
using UnityEngine;
using TMPro; // Wajib untuk TextMeshPro

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager instance; // Singleton

    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI notificationText;
    [SerializeField] private float displayDuration = 2f; // Berapa lama teks muncul

    private Coroutine currentCoroutine;

    void Awake()
    {
        // Setup Singleton
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Sembunyikan teks saat game mulai
        if (notificationText != null)
            notificationText.text = "";
    }

    // Fungsi ini bisa dipanggil dari mana saja
    public void ShowNotification(string message, Color color)
    {
        if (notificationText == null) return;

        // Jika ada pesan sedang tampil, stop dulu biar bisa diganti pesan baru
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(DisplayMessage(message, color));
    }

    // Overload fungsi (jika tidak mau set warna, pakai warna putih default)
    public void ShowNotification(string message)
    {
        ShowNotification(message, Color.white);
    }

    IEnumerator DisplayMessage(string message, Color color)
    {
    // PASTIKAN object aktif dulu
    if (!notificationText.gameObject.activeSelf)
        notificationText.gameObject.SetActive(true);
    
    notificationText.text = message;
    notificationText.color = color;

    yield return new WaitForSeconds(displayDuration);

    notificationText.text = "";
    // JANGAN set active false jika mungkin ada pesan lain
    // Cukup kosongkan text saja
    }
}