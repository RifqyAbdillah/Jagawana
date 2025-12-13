// File: Hunter.cs (Versi BARU - Sesuai Instruksi Anda)
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Hunter : MonoBehaviour,ICatchable
{
    // State machine BARU berdasarkan permintaan Anda
    public enum HunterState
    {
        Wandering,  // Patroli mencari animal
        Chasing,    // Mengejar Animal
        Fleeing,    // Lari dari Player
        Caught      // Tertangkap
    }

    [Header("Pengaturan AI")]
    [SerializeField] private float wanderSpeed = 2f;
    [SerializeField] private float chaseSpeed = 6f; // Kecepatan mengejar animal
    [SerializeField] private float runSpeed = 5f;   // Kecepatan lari dari player
    [SerializeField] private float playerDetectionRadius = 15f; // Radius "takut" player
    [SerializeField] private float animalDetectionRadius = 20f; // Radius "melihat" animal
    [SerializeField] private float wanderTime = 5f;
    [SerializeField] private float catchDistance = 2f;
    
    // Komponen
    private CharacterController controller;
    private Animator animator;
    private HunterState currentState;
    
    // Referensi target
    private Transform player;

    // Internal
    private float stateTimer;
    private Vector3 moveDirection = Vector3.zero;
    private Vector3 velocity = Vector3.zero;
    private float gravity = -20f;

    // Properti ini diperlukan oleh Player.cs
    public bool IsCaught => currentState == HunterState.Caught; 
    public HunterState CurrentState => currentState;
    public Vector3 MoveDirection => moveDirection;

    public bool IsAlreadyCaught => IsCaught;

    public void BeCaught()
    {
        // Panggil fungsi Caught() asli Anda
        Caught();
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>(); 
        // Cari player satu kali saja
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
            player = playerObject.transform;

        currentState = HunterState.Wandering;
        stateTimer = wanderTime;

        if (TaskManager.instance != null) 
            TaskManager.instance.RegisterHunter();
    }

    void Update()
    {
        // State Machine dengan Prioritas
        
        // Prioritas 1: Jika tertangkap, jangan lakukan apa-apa
        if (currentState == HunterState.Caught) {
            UpdateAnimator();
            return; 
        }
        // Cek ancaman dan target
        Transform nearestPlayer = CheckForPlayer();
        Transform nearestAnimal = CheckForAnimal();

        // Prioritas 2: Lari dari Player
        if (nearestPlayer != null)
        {
            currentState = HunterState.Fleeing;
            Flee(nearestPlayer);
        }
        // Prioritas 3: Kejar Animal (HANYA jika Player tidak ada)
        else if (nearestAnimal != null)
        {
            currentState = HunterState.Chasing;
            Chase(nearestAnimal);
        }
        // Prioritas 4: Patroli
        else
        {
            currentState = HunterState.Wandering;
            Wander();
        }
        
        ApplyGravity();
        UpdateAnimator();
    }

    //Animator
    void UpdateAnimator()
    {
        if (animator == null) return;

        // Tentukan status bergerak dan berlari
        bool isMoving = false;
        bool isRunning = false;

        switch (currentState)
        {

            case HunterState.Wandering:
                // Wandering = Walk (gerak pelan)
                isMoving = (moveDirection != Vector3.zero);
                isRunning = false;
                break;

            case HunterState.Chasing:
                // Chasing = Run (kejar animal cepat)
                isMoving = true;
                isRunning = true;
                break;

            case HunterState.Fleeing:
                // Fleeing = Run (lari dari player)
                isMoving = true;
                isRunning = true;
                break;

            case HunterState.Caught:
                // Caught = Idle (diam tidak bergerak)
                isMoving = false;
                isRunning = false;
                break;
        }

        // Set parameter animator
        animator.SetBool("IsMoving", isMoving);
        animator.SetBool("IsRunning", isRunning);
    }

    // --- Cek Lingkungan ---

    Transform CheckForPlayer()
    {
        if (player == null) return null;
        if (Vector3.Distance(transform.position, player.position) < playerDetectionRadius)
            return player;
        return null;
    }

    Transform CheckForAnimal()
    {
        GameObject[] animals = GameObject.FindGameObjectsWithTag("Animal");
        if (animals.Length == 0) return null;

        Transform nearest = null;
        float nearestDist = animalDetectionRadius;

        foreach (GameObject a in animals)
        {
            float dist = Vector3.Distance(transform.position, a.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = a.transform;
            }
        }
        return nearest;
    }

    // --- Aksi AI ---

    void Wander()
    {
        stateTimer -= Time.deltaTime;
        controller.Move((moveDirection * wanderSpeed + velocity) * Time.deltaTime);

        if (moveDirection != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(moveDirection);

        if (stateTimer <= 0)
        {
            stateTimer = wanderTime;
            moveDirection = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
        }
    }

    void Chase(Transform target)
    {
        if (target == null) return; // Safety check

        float dist = Vector3.Distance(transform.position, target.position);

        // 1. Cek apakah sudah cukup dekat untuk menangkap
        if (dist <= catchDistance)
        {
            // Ambil komponen Animal dari target
            Animal animalScript = target.GetComponent<Animal>();
            
            if (animalScript != null)
            {
                // Panggil fungsi tangkap di Animal
                animalScript.GetCaughtByHunter();
                
                // Reset state hunter agar mencari target baru
                currentState = HunterState.Wandering;
                stateTimer = wanderTime;
                return; // Keluar dari fungsi
            }
        }

        Vector3 dir = (target.position - transform.position).normalized;
        dir.y = 0;
        moveDirection = dir;
        
        Vector3 move = (moveDirection * chaseSpeed + velocity) * Time.deltaTime;
        controller.Move(move);
        transform.rotation = Quaternion.LookRotation(moveDirection);
    }

    void Flee(Transform threat)
    {
        Vector3 runDirection = (transform.position - threat.position).normalized;
        runDirection.y = 0; 
        
        Vector3 move = (runDirection * runSpeed + velocity) * Time.deltaTime;
        controller.Move(move);

        if(runDirection != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(runDirection);
    }
    
    void ApplyGravity()
    {
        if (controller.isGrounded)
            velocity.y = -2f;
        else
            velocity.y += gravity * Time.deltaTime;
    }

    // Fungsi ini DIPERLUKAN oleh Player.cs
    public void Caught()
    {
        currentState = HunterState.Caught;
        moveDirection = Vector3.zero;
        velocity = Vector3.zero;
        controller.Move(Vector3.zero); // Berhenti total

        // Hapus kode tembak/peluru, ganti dengan logika "tertangkap"
        GetComponent<Renderer>().material.color = Color.gray;
        Debug.Log($"{name} telah tertangkap!");

        if (TaskManager.instance != null) TaskManager.instance.HunterCaught();
        
        Destroy(gameObject, 0.5f);
       // Cursor.lockState = CursorLockMode.None;
        //Cursor.visible = true;

        // 4. Pindah ke Scene Game Win <---
        //SceneManager.LoadScene(4);
    }
}