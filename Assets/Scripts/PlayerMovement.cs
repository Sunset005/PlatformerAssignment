using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class PlayerMovement : MonoBehaviour
{
    float moveSpeed = 5f;

    Rigidbody2D rb;

    float jumpForce = 6f;

    SpriteRenderer spriteRenderer;

    int maxJumps = 2;

    int jumpsRemaining;

    public static PlayerMovement Instance;

    public GameObject LevelPanel;
    bool levelFinished = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        jumpsRemaining = maxJumps;
    }

    // Update is called once per frame
    void Update()
    {
        float moveInput = 0f;
        if (Keyboard.current.aKey.isPressed)
        {
            moveInput = -1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            moveInput = 1f;
        }
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    
        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
        } 

        if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
        } 

        if (levelFinished && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }  


    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = maxJumps;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            RestartLevel();
        }

        if (other.CompareTag("Flag"))
        {
            Debug.Log("Level Finished!");
            Debug.Log("Press Enter to Restart");
            ShowLevelComplete();
        }

        if (other.CompareTag("Enemy"))
        {
            RestartLevel();
        }

        if (other.CompareTag("Coin"))
        {
            Debug.Log("Coin collected!");
            LevelManager.Instance.AddCoin();
            Destroy(other.gameObject);
        }
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ShowLevelComplete()
    {
        levelFinished = true;
        LevelPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}
