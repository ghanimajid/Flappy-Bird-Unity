using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Floating")]
    [SerializeField] private float floatAmplitude = 0.1f;
    [SerializeField] private float floatSpeed = 4f;

    [Header("Movement")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float rotationSpeed = 20f;

    private Rigidbody2D rb;
    private Vector3 initialPosition;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        initialPosition = Vector3.zero;
        rb.simulated = false; // basically controls gravity when off teh bird just keeps floating 
    }
    void Update()
    { // called once every frame 
        if (GameManager.Instance.GameState == GameState.Home || GameManager.Instance.GameState == GameState.GetReady)
        {
            FloatIdle(); // if not playing keep on floating 
        }
        if (GameManager.Instance.GameState == GameState.Playing)
        {
            RotatePlayer();
        }
    }
    private void FloatIdle()
    {
        // this is manual positioning (has nothing to do with physics)
        float newY = initialPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude; // creates a sin wave and maintains it so the bird floats smoothly 
        transform.position = new Vector3(initialPosition.x, newY, initialPosition.z);
    }
    private void RotatePlayer()
    {
        float angle = Mathf.Clamp(rb.linearVelocity.y * 5f, -90f, 30f);
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.Euler(0, 0, angle),
            rotationSpeed * Time.deltaTime
            );
    }
    public void OnTap(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (GameManager.Instance.GameState == GameState.Home || GameManager.Instance.GameState == GameState.GameOver) return;

        if (GameManager.Instance.GameState == GameState.GetReady) // start the game on the first tap
        {
            GameManager.Instance.GamePlay();
            rb.simulated = true;
        }
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // keeps the x position but sets y to 0  so the jump isnt inconsistent
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        AudioManager.Instance.Fly();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.Instance.GameState == GameState.GameOver) return;
        if (!collision.collider.CompareTag("Obstacle")) return;

        AudioManager.Instance.Hit();
        StartCoroutine(DieSoundDelay());
        GameManager.Instance.GameOver();
    }

    IEnumerator DieSoundDelay() // coroutine that waits for a few seconds tehn plays sound
    {
        yield return new WaitForSeconds(0.3f);
        AudioManager.Instance.Die();
    }
    public void ResetPlayer()
    {
        rb.simulated = false;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        initialPosition = new Vector3(0f, 0f, 0f);
        transform.position = initialPosition;
        transform.rotation = Quaternion.identity;
    }
}

