
using UnityEngine;
using UnityEngine.SceneManagement; // Required for restarting
public class HazardZone : MonoBehaviour
{
    public float warningRadius = 3.0f; // Distance to start shaking
    public float killRadius = 0.8f;    // Distance to trigger restart
    public float shakeIntensity = 0.1f;
    
    public Color warningColor = Color.red;


    private Transform playerTransform;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Vector3 originalPosition;


    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        originalPosition = transform.position;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
        else
        {
            Debug.LogError("Player not found! Make sure Player object is tagged 'Player'.");
        }
    }


    void Update()
    {
        if (playerTransform == null) return;


        // Calculate Distance Manually
        float distance = Vector2.Distance(transform.position, playerTransform.position);


        if (distance < killRadius)
        {
            // KILL CONDITION: Restart Scene
            RestartScene();
        }
        else if (distance < warningRadius)
        {
            // WARNING CONDITION: Shake and Change Color
            PerformWarningEffect();
        }
        else
        {
            // IDLE CONDITION: Reset visuals
            ResetVisuals();
        }
    }


    void PerformWarningEffect()
    {
        // Turn Red
        spriteRenderer.color = warningColor;


        // Shake: Move randomly within a small circle around original position
        transform.position = originalPosition + (Vector3)(Random.insideUnitCircle * shakeIntensity);
    }


    void ResetVisuals()
    {
        spriteRenderer.color = originalColor;
        transform.position = originalPosition;
    }


    void RestartScene()
    {
        // Reloads the currently active scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
