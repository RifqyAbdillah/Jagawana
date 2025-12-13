using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    public Camera playerCamera;
    private CharacterController controller;
    private Transform hunter;

    // Character Movement
    public float moveSpeed = 5f;
    public float runSpeed = 100f;
    public float jumpHeight = 3f;
    public float gravity = -20f;

    // --- UI FEEDBACK ---
    [Header("UI Feedback")]
    [SerializeField] private TextMeshProUGUI catchPromptText; // Text untuk "Tekan E untuk menangkap"
    [SerializeField] private TextMeshProUGUI trapPromptText;  // Text untuk "Tekan E untuk melepaskan perangkap"
    
    [Header("Interaction Settings")]
    public float catchDistance = 3f; // Jarak untuk interaksi (hunter & trap)

    // Camera Look
    public float lookSpeed = 2.0f;
    public float lookXLimit = 80.0f;
    private float rotationX = 0f;

    private Vector3 moveDirection = Vector3.zero;
    private Vector3 velocity = Vector3.zero;

    // --- VARIABEL BARU UNTUK PAUSE ---
    [Header("Pause Settings")]
    [SerializeField] private string pauseSceneName = "PauseMenu";
    private bool isPaused = false; // Status pause saat ini

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Kunci kursor mouse di tengah layar
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Sembunyikan kedua teks saat game dimulai
        if (catchPromptText != null)
        {
            catchPromptText.gameObject.SetActive(false);
        }
        
        if (trapPromptText != null)
        {
            trapPromptText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Panggil fungsi Pause/Unpause
        HandlePauseInput();
        
        // Hentikan semua input game jika sedang pause
        if (isPaused)
        {
            return;
        }
        // --- existing movement code ---
        bool isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        bool isRunning = Input.GetKey(KeyCode.LeftShift) && isGrounded;
        float currentSpeed = isRunning ? runSpeed : moveSpeed;

        float kanankiri = Input.GetAxis("Horizontal");
        float majumundur = Input.GetAxis("Vertical");

        Vector3 moveInput = (transform.forward * majumundur) + (transform.right * kanankiri);
        moveDirection = moveInput.normalized * currentSpeed;

        if (Input.GetButtonDown("Jump") && isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;

        controller.Move(moveDirection * Time.deltaTime);
        controller.Move(velocity * Time.deltaTime);

        float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.Rotate(Vector3.up * mouseX);

        HandleInteractionInput();
        UpdateInteractionUI(); // Update UI untuk Hunter dan Trap
    }

    // --- FUNGSI BARU: Mengelola Input Pause (ESC) ---
    void HandlePauseInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused)
            {
                PauseGame();
            } 
        }
    }

    // --- FUNGSI BARU: Pause Game ---
    private void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        
        // Munculkan kursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        //Muat Scene Pause secara Additive (ditumpuk di atas scene game)
        SceneManager.LoadScene("PauseMenu", LoadSceneMode.Additive);
        
        Debug.Log("Game dipause. Memuat scene: " + "PauseMenu");
    }
    
    // --- FUNGSI BARU: Resume Game (Dipanggil dari GamePauseUI saat tombol Resume ditekan) ---
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        
        //Kunci kursor kembali
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void HandleInteractionInput()
    {
        if (Input.GetKeyDown(KeyCode.E)) // Tekan E
        {
            // 1. Cari objek terdekat yang bisa ditangkap (Hunter ATAU Trap)
            ICatchable nearestTarget = FindNearestCatchable();
            
            if (nearestTarget != null)
            {
                // 2. Cek apakah target tersebut sudah ditangkap/dibersihkan?
                if (!nearestTarget.IsAlreadyCaught)
                {
                    // 3. Eksekusi
                    nearestTarget.BeCaught();
                    Debug.Log("Interaksi berhasil!");
                }
            }
        }
    }    

    ICatchable FindNearestCatchable()
    {
        // Cari semua script yang pakai Interface ICatchable
        MonoBehaviour[] allScripts = FindObjectsOfType<MonoBehaviour>();
        
        ICatchable nearest = null;
        float nearestDist = float.MaxValue;

        foreach (MonoBehaviour script in allScripts)
        {
            if (script is ICatchable catchableObject) // Cek apakah dia punya kontrak ICatchable
            {
                // Cek Jarak (Radius catchDistance meter)
                float dist = Vector3.Distance(transform.position, script.transform.position);
                if (dist < catchDistance && dist < nearestDist) 
                {
                    nearestDist = dist;
                    nearest = catchableObject;
                }
            }
        }
        return nearest;
    }

Hunter FindNearestHunter()
{
    Hunter[] allHunters = FindObjectsOfType<Hunter>();
        
    Hunter nearest = null;
    float nearestDist = float.MaxValue;

    foreach (Hunter hunter in allHunters)
    {
        // Cek Jarak
        float dist = Vector3.Distance(transform.position, hunter.transform.position);
        if (dist < catchDistance && dist < nearestDist) 
        {
            nearestDist = dist;
            nearest = hunter;
        }
    }
    return nearest;
}
    
    // --- FUNGSI BARU: Cari Trap Terdekat ---
    Trap FindNearestTrap()
    {
        Trap[] allTraps = FindObjectsOfType<Trap>();
        
        Trap nearest = null;
        float nearestDist = float.MaxValue;

        foreach (Trap trap in allTraps)
        {
            // Cek Jarak
            float dist = Vector3.Distance(transform.position, trap.transform.position);
            if (dist < catchDistance && dist < nearestDist) 
            {
                nearestDist = dist;
                nearest = trap;
            }
        }
        return nearest;
    }
    
    // --- FUNGSI UPDATE UI (Gabungan Hunter & Trap) ---
    void UpdateInteractionUI()
    {
        // Reset kedua UI dulu
        bool showCatchPrompt = false;
        bool showTrapPrompt = false;
        
        // 1. CEK HUNTER
        if (catchPromptText != null)
        {
            Hunter nearestHunter = FindNearestHunter();

            if (nearestHunter != null && !nearestHunter.IsCaught)
            {
                float dist = Vector3.Distance(transform.position, nearestHunter.transform.position);
                
                if (dist < catchDistance)
                {
                    showCatchPrompt = true;
                }
            }
            
            catchPromptText.gameObject.SetActive(showCatchPrompt);
        }
        
        // 2. CEK TRAP
        if (trapPromptText != null)
        {
            Trap nearestTrap = FindNearestTrap();

            if (nearestTrap != null && !nearestTrap.IsAlreadyCaught) // Menggunakan property dari ICatchable
            {
                float dist = Vector3.Distance(transform.position, nearestTrap.transform.position);
                
                if (dist < catchDistance)
                {
                    showTrapPrompt = true;
                }
            }
            
            trapPromptText.gameObject.SetActive(showTrapPrompt);
        }
    }

    
}