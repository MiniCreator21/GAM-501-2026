using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    #region Health & Stamina Variables
    [Header ("Health & Stamina")]
    public float maxLives = 3f;
    public float lives = 3f;
    private bool playerDefeated = false;
    public float maxStamina = 60f;
    [SerializeField] private float staminaRegenerationRate = 12f;
    [SerializeField] private float staminaMultiplier = 84f;
    [SerializeField] private float staminaRegenWaitTime = 2f;
    public float stamina = 60f;
    private bool staminaRegenerating = false;
    private bool gameWon = false;
    #endregion

    #region Movement Variables 
    [Header ("Movement")]
    [SerializeField] private float maxSwimSpeed = 16f;
    [SerializeField] private float swimForce = 10f;
    [SerializeField] private float drag = 2f;

    [SerializeField] private float rotationSpeed = 300f;

    [SerializeField] private float sprintBurstStrength = 36f;
    [SerializeField] private float sprintMultiplier = 1.8f;
    [SerializeField] private float sprintForceMultiplier = 1.5f;
    private bool sprintBurst = false;
    private bool sprinting = false;
    #endregion

    #region Collectable Item Variables
    [Header ("Collectable Items")]
    public ItemDefinition[] collectableItems;
    public int[] itemsCollected;
    #endregion
    
    #region Dependencies 
    [Header ("Dependencies")]
    [SerializeField] private UIManager uIManager;
    [SerializeField] private AudioManager audioManager;
    private Camera mainCamera;
    private Rigidbody2D rb;
    private PlayerInputActions inputActions;
    #endregion

    #region Awake 
    void Awake()
    {
        inputActions = new PlayerInputActions();
        inputActions.Player.Enable();
    }
    #endregion

    #region Start
    void Start()
    {
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        itemsCollected = new int[collectableItems.Length];
        InitialiseHealthStamina();
    }

    private void InitialiseHealthStamina()
    {
        lives = maxLives;
        stamina = maxStamina;
    }
    #endregion

    #region Update 
    void Update()
    {
        //Debug.Log(lives);
        if (!playerDefeated) if (CheckForDeath())
        {
            playerDefeated = true;
            uIManager.ShowLose();
            audioManager.Player_Defeated_Trigger();
            Destroy(gameObject);
        }
    }
    
    void FixedUpdate()
    {
        ToMouseMovement(maxSwimSpeed);
    }

    private void ToMouseMovement(float maxSpeed)
    {
        Vector2 directionToMouse = VectorToMouse();
        if (directionToMouse.sqrMagnitude < 0.01f) return; //if close enough to mouse, no movement 

        directionToMouse = directionToMouse.normalized;
        float mouseAngle = Mathf.Atan2(directionToMouse.y, directionToMouse.x) * Mathf.Rad2Deg;
        float newAngle = Mathf.MoveTowardsAngle(rb.rotation, mouseAngle, rotationSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(newAngle);

        if (sprinting) if (stamina <= 0)
        {
            StopSprint();
            audioManager.Player_Stamina_Empty_Trigger();
        }
        float currentMaxSpeed = sprinting && stamina > 0 ? maxSpeed * sprintMultiplier : maxSpeed;
        float currentForce = sprinting && stamina > 0 ? swimForce * sprintForceMultiplier : swimForce; 
        
        float distance = directionToMouse.magnitude;
        float targetSpeed = Mathf.Min(currentMaxSpeed, distance * currentForce);
        Vector2 targetVelocity = directionToMouse * targetSpeed;
        Vector2 velocityDifference = targetVelocity - rb.linearVelocity;
        if (!sprintBurst)
        {
            rb.AddForce(velocityDifference * currentForce - (rb.linearVelocity * drag));
            if (sprinting) TakeStamina(currentForce / staminaMultiplier);
        }
        else
        {
            rb.AddForce(VectorToMouse().normalized * sprintBurstStrength);
            TakeStamina(sprintBurstStrength / staminaMultiplier);
        }
    }
    #endregion

    #region Sprint 
    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (stamina <= 0.5f)
            {
                audioManager.Player_Stamina_Empty_Trigger();
            }
            else 
            {
                sprinting = true;
                audioManager.Player_Swim_Switch_Trigger(sprinting);
                StartCoroutine(SprintBurst());
            }
        }
        else if (context.canceled)
        {
            StopSprint();
        }
    }
    private void StopSprint()
    {
        sprinting = false; 
        audioManager.Player_Swim_Switch_Trigger(sprinting);
        StartStaminaRegeneration();
    }
    
    private IEnumerator SprintBurst()
    {
        sprintBurst = true;
        audioManager.Player_Swim_SprintBurst_Trigger();
        yield return new WaitForSeconds(0.25f);
        sprintBurst = false;
    }
    #endregion

    #region Stamina
    private void TakeStamina(float staminaTaken)
    {
        if (gameWon) return;
        stamina -= staminaTaken;
        stamina = Mathf.Clamp(stamina, 0f, maxStamina);
    }
    
    private void StartStaminaRegeneration()
    {
        if (!staminaRegenerating)
        { 
            staminaRegenerating = true; 
            StartCoroutine(WaitForStaminaRegeneration()); 
        }
    }
    private IEnumerator WaitForStaminaRegeneration()
    {
        yield return new WaitForSeconds(staminaRegenWaitTime);
        StartCoroutine(RegenerateStamina());
    }

    private IEnumerator RegenerateStamina()
    {
        if (stamina >= maxStamina || sprinting){ staminaRegenerating = false; yield break; }
        stamina += staminaRegenerationRate / staminaMultiplier;
        stamina = Mathf.Clamp(stamina, 0f, maxStamina);
        yield return new WaitForFixedUpdate();
        StartCoroutine(RegenerateStamina());
    }
    #endregion

    #region Health
    public void Damage(float amount, GameObject attacker)
    {
        if (gameWon) return;
        lives -= amount;
        lives = Mathf.Round(lives * 100f) / 100f;
        lives = Mathf.Clamp(lives, 0f, maxLives);
        if (attacker.name.Contains("Poison")) audioManager.Player_Hurt_Poison_Trigger();
        else audioManager.Player_Hurt_Trigger();
    }
    public void Heal(float amount)
    {
        lives += amount;
        lives = Mathf.Clamp(lives, 0f, maxLives);
    }

    private bool CheckForDeath()
    {
        if (gameWon) return false;
        if (lives <= 0) return true;
        else return false;
    }
    #endregion

    #region Mouse Input 
    private Vector2 VectorToMouse()
    {
        Vector2 mousePosition = GetMouseWorldPosition();
        return mousePosition - rb.position;
    }

    private Vector2 GetMouseWorldPosition()
    {
        return mainCamera.ScreenToWorldPoint(inputActions.Player.MousePosition.ReadValue<Vector2>());
    }
    #endregion

    #region Item Collection 
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Collectable"))
        {
            for (int i = 0; i < collectableItems.Length; i++)
            {
                if (collision.name == collectableItems[i].displayName)
                {
                    itemsCollected[i] += 1;
                    Destroy(collision.gameObject);
                    audioManager.Collect_FoodItem_Trigger();
                    //Debug.Log("Collected item: " + collision.name);
                }
            }
        }
    }
    #endregion

    #region Enable / Disable 
    void OnEnable()
    {
        inputActions.Player.Sprint.started += OnSprint;
        inputActions.Player.Sprint.canceled += OnSprint;
    }
    void OnDisable()
    {
        inputActions.Player.Sprint.started -= OnSprint;
        inputActions.Player.Sprint.canceled -= OnSprint;
    }
    void OnDestroy()
    {
        inputActions.Player.Sprint.started -= OnSprint;
        inputActions.Player.Sprint.canceled -= OnSprint;
        inputActions.Disable();
    }
    #endregion

    public void GameWin()
    {
        gameWon = true;
        Debug.Log("YAAYYYY!!!!!!");
    }
}