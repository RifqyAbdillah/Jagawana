using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Animal : MonoBehaviour
{
    public enum AnimalState { Idle, Walk, Run, Trapped, Dead }

    private CharacterController controller;
    private Animator animator;
    public AnimalState currentState = AnimalState.Idle;
    
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 7f; 
    [SerializeField] private float idleTime = 3f;
    [SerializeField] private float walkTime = 5f;
    [SerializeField] private float detectionRadius = 20f;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float trappedDamagePerSecond = 20f;
    [SerializeField] private float deathDelay = 3f;
    [SerializeField] private HealthBar healthBar;

    private float health;
    private float stateTimer;
    private Vector3 moveDirection;
    private Vector3 velocity;
    private float gravity = -20f;

    private Transform threatToFleeFrom = null;

    private bool isTrapped = false;
    private Trap currentTrap;

    public Transform player;
    public float releaseRadius = 3f;
    private bool isDying = false; // FLAG UNTUK MENCEGAH DOUBLE CALL

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        currentState = AnimalState.Idle;
        stateTimer = idleTime;
        health = maxHealth;
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
    }

    void Update()
    {
        if (currentState == AnimalState.Trapped) 
        {
            CheckPlayerReleaseInput();
            ApplyTrapDamage();
            ApplyGravityWhileTrapped(); 
            UpdateAnimations();
            return;
        }        

        CheckForThreats();

        switch (currentState)
        {
            case AnimalState.Idle: Idle(); break;
            case AnimalState.Walk: Walk(); break;
            case AnimalState.Run: Run(); break;
        }

        ApplyGravity(); 
        UpdateAnimations();
    }

    void UpdateAnimations()
    {
        if (animator == null) return;

        switch (currentState)
        {
            case AnimalState.Idle:
            case AnimalState.Trapped:
                animator.SetBool("IsMoving", false);
                animator.SetBool("IsRunning", false);
                break;

            case AnimalState.Walk:
                animator.SetBool("IsMoving", true);
                animator.SetBool("IsRunning", false);
                break;

            case AnimalState.Run:
                animator.SetBool("IsMoving", true);
                animator.SetBool("IsRunning", true);
                break;

            case AnimalState.Dead:
                animator.SetBool("IsMoving", false);
                animator.SetBool("IsRunning", false);
                break;
        }
    }

    public void SetTrapped(Trap trap)
    {
        currentTrap = trap;
        isTrapped = true;
        currentState = AnimalState.Trapped;

        moveDirection = Vector3.zero;
        velocity = Vector3.zero;

        Debug.Log($"{name} terjebak oleh trap!");
    }

    public void GetTrapped()
    {
        currentState = AnimalState.Trapped;
        
        if(controller != null) controller.enabled = false;
    }

    public void GetCaughtByHunter()
    {
        if (isDying) return; // PENTING: Cegah double call
        isDying = true;
        
        if (NotificationManager.instance != null)
        {
            string animalName = gameObject.name.Replace("(Clone)", "").Trim();
            NotificationManager.instance.ShowNotification($"Hunter menangkap {animalName}!", Color.red);
        }

        Die();
    }

    public void CheckPlayerReleaseInput()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= releaseRadius)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                ReleaseFromTrap();
            }
        }
    }

    public void ReleaseFromTrap()
    {
        if (!isTrapped) return;

        isTrapped = false;
        currentTrap = null;

        currentState = AnimalState.Idle;
        stateTimer = idleTime;

        Debug.Log($"{name} berhasil keluar dari trap.");
    }

    void ApplyTrapDamage()
    {
        health -= trappedDamagePerSecond * Time.deltaTime;
        if (healthBar != null)
        {
            healthBar.SetHealth(health);
        }
        if (health <= 0)
        {
            Eliminated();
        }
    }

    void ApplyGravityWhileTrapped()
    {
        if (!controller.isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }

    void Eliminated()
    {
        if (isDying) return; // PENTING: Cegah dipanggil berkali-kali
        isDying = true;
        
        if (NotificationManager.instance != null)
        {
            string animalName = gameObject.name.Replace("(Clone)", "").Trim();
            NotificationManager.instance.ShowNotification($"{animalName} mati karena trap!", new Color(1f, 0.5f, 0f));
        }
        
        Die();
        Debug.Log($"{name} mati karena trap.");
    }

    void Die()
    {
        if (currentState == AnimalState.Dead) return; // Double check
        
        currentState = AnimalState.Dead;
        
        if (controller != null)
            controller.enabled = false;
        
        if (animator != null)
            animator.SetTrigger("Die");
        
        Debug.Log($"{name} mati.");

        Destroy(gameObject, deathDelay);
    }

    void ApplyGravity()
    {
        if (controller.isGrounded)
            velocity.y = -2f;
        else
            velocity.y += gravity * Time.deltaTime;
        
        if (currentState == AnimalState.Idle)
        {
            controller.Move(velocity * Time.deltaTime);
        }
    }

    void CheckForThreats()
    {
        Transform nearestThreat = null;
        float nearestDist = detectionRadius;

        GameObject[] hunters = GameObject.FindGameObjectsWithTag("Hunter");
        foreach (GameObject h in hunters)
        {
            float dist = Vector3.Distance(transform.position, h.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearestThreat = h.transform;
            }
        }
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            float playerDist = Vector3.Distance(transform.position, player.transform.position);
            if (playerDist < nearestDist)
            {
                nearestDist = playerDist;
                nearestThreat = player.transform;
            }
        }

        if (nearestThreat != null)
        {
            currentState = AnimalState.Run;
            threatToFleeFrom = nearestThreat;
        }
        else if (currentState == AnimalState.Run && threatToFleeFrom != null)
        {
            if (Vector3.Distance(transform.position, threatToFleeFrom.position) > detectionRadius * 1.5f)
            {
                currentState = AnimalState.Idle;
                threatToFleeFrom = null;
            }
        }
    }

    void Idle()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0)
        {
            currentState = AnimalState.Walk;
            stateTimer = walkTime;
            SetRandomDirection();
        }
    }

    void Walk()
    {
        stateTimer -= Time.deltaTime;
    
        if (moveDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(moveDirection); 
        }
    
        Vector3 move = (moveDirection * walkSpeed + velocity) * Time.deltaTime;
        controller.Move(move);
    
        if (stateTimer <= 0)
        {
            currentState = AnimalState.Idle;
            stateTimer = idleTime;
        }
    }

    void Run()
    {
        if (threatToFleeFrom == null)
        {
            currentState = AnimalState.Idle;
            stateTimer = idleTime;
            return;
        }
    
        Vector3 runDirection = (transform.position - threatToFleeFrom.position).normalized;
        runDirection.y = 0;
    
        if (runDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(runDirection);
        }
    
        Vector3 move = (runDirection * runSpeed + velocity) * Time.deltaTime;
        controller.Move(move);
    }

    void SetRandomDirection()
    {
        moveDirection = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
    }
}