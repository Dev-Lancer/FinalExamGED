using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float acceleration = 10f;
    public float deceleration = 10f;
    private float hori = 0.0f;


    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    public event Action<int, int> OnHealthChanged; 
    public event Action OnPlayerDied;
    public GameManager manager;
    public GameObject respawnPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindAnyObjectByType<GameManager>();
        manager.StartGame();
        respawnPoint = GameObject.FindGameObjectWithTag("RespawnPoint");
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        hori = 0.0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            hori = -1.0f;
        }

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            hori = 1.0f;
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        float targetSpeed = hori * moveSpeed;
        float speedDifference = targetSpeed - GetComponent<Rigidbody2D>().linearVelocity.x;
        float rate;
        if (Mathf.Abs(hori) > 0.01f)
        {
            rate = acceleration;
        }
        else
        {
            rate = deceleration;
        }

        float movement = speedDifference * rate;

        rb.AddForce(Vector2.right * movement);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Void")
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player Died!!!");
        this.transform.position = respawnPoint.transform.position;
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);


        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth == 0)
        {
            OnPlayerDied?.Invoke();
        }
    }

}
