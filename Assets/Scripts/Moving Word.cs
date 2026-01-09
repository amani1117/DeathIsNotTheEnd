using UnityEngine;
using TMPro;

public class MovingWord : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 120f;                  // Movement speed
    public RectTransform dangerLine;            // Reference to the line that triggers GameOver
    public TypingGame gameManager;              // Reference to main game manager
    [HideInInspector]
    public string word;                         // The text this word represents

    [HideInInspector]
    public RectTransform rectTransform;         // Cached RectTransform

void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    void Start()
    {
       
        if (dangerLine == null)
        Debug.LogError("Danger line not assigned on " + gameObject.name);

        if (gameManager == null)
        Debug.LogError("Game manager not assigned on " + gameObject.name);

    }

    void Update()
    {
         if (gameManager == null || dangerLine == null || rectTransform == null)
        return;
        if (gameManager.isPaused) return;

        // Move word right
        rectTransform.anchoredPosition += Vector2.right * speed * Time.deltaTime;
        
        // Check if it hits danger line
        if (rectTransform.anchoredPosition.x >= dangerLine.anchoredPosition.x)
        {
            gameManager.GameOver();
            Destroy(gameObject);
        }
    }
}
