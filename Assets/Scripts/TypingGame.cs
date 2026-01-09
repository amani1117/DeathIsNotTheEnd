using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TypingGame : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField inputText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI feedbackText;
    public TMP_Text pauseButtonText;

    [Header("Word System")]
    public MovingWord wordPrefab;        // TMP_Text prefab with MovingWord script
    public RectTransform spawnPoint;     // left side spawn
    public RectTransform dangerLine;     // right side line
    public RectTransform canvas;         // Canvas for parenting spawned words

    [Header("Spawn Settings")]
    public float minY = -5f;    // vertical spawn range
    public float maxY = 100f;
    public float spawnInterval = 2.5f;   // time between spawns

    [HideInInspector]
    public bool isPaused = false;
    [Header("Audio")]
    public AudioSource typingSound;
    string[] words = { "Vanity", "Hubris", "Conceit", "Boastfulness", "Egotism", "Narcissism", "Superiority", "Self-importance", "Overconfidence", "Haughtiness",
    "Covetousness", "Resentment", "Greed", "Spite", "Malice", "Rivalry", "Bitterness", "Grudge", "Lust for power", "Pettiness",
    "Rage", "Hatred", "Vengeance", "Violence", "Aggression", "Hostility", "Cruelty", "Spitefulness", "Irritability", "Maliciousness",
    "Adultery", "Fornication", "Promiscuity", "Obsession", "Carnality", "Seduction", "Infidelity", "Obscene behavior", "Lechery", "Sensuality",
    "Overeating", "Drunkenness", "Excess", "Greed", "Wastefulness", "Intemperance", "Gluttony", "Hedonism", "Bingeing", "Sloth toward moderation",
    "Hoarding", "Selfishness", "Exploitation", "Materialism", "Corruption", "Bribery", "Extortion", "Stinginess", "Rapacity", "Obsession with wealth",
    "Indolence", "Apathy", "Neglect", "Procrastination", "Idleness", "Complacency", "Lethargy", "Passivity", "Avoidance", "Inertia",
    "Lying", "Cheating", "Stealing", "Fraud", "Hypocrisy", "Betrayal", "Manipulation", "Trickery", "Falsehood", "Duplicity",
    "Blasphemy", "Sacrilege", "Corruption", "Intolerance", "Oppression", "Cruelty to animals", "Gambling", "Witchcraft", "Idolization", "Infidelity"};
    List<MovingWord> activeWords = new List<MovingWord>();
    int score = 0;

    void Start()
    {
        inputText.onSubmit.AddListener(delegate { CheckWord(); });
        inputText.ActivateInputField();
        UpdateScore();
        // Start spawning words repeatedly
        InvokeRepeating(nameof(SpawnWord), 1f, spawnInterval);
    }

    void SpawnWord()
    {
        Vector2 spawnPos = spawnPoint.anchoredPosition;
        spawnPos.y = Random.Range(minY, maxY);

        // Instantiate word
        MovingWord newWord = Instantiate(wordPrefab, canvas);
        newWord.rectTransform.anchoredPosition = spawnPos;

        // Assign word text
        newWord.word = words[Random.Range(0, words.Length)];
        newWord.GetComponent<TextMeshProUGUI>().text = newWord.word;

        newWord.dangerLine = dangerLine;
        newWord.gameManager = this;

        activeWords.Add(newWord);
        inputText.ActivateInputField();
    }

    void CheckWord()
    {
        if (isPaused) return;

        string typed = inputText.text.Trim();
        

        for (int i = activeWords.Count - 1; i >= 0; i--)
        {
            MovingWord mw = activeWords[i];
            if (mw.word == typed)
            {
                score++;
                UpdateScore();

                activeWords.RemoveAt(i);
                Destroy(mw.gameObject);

            
                break;
            }
        }

       

        inputText.text = "";
        inputText.ActivateInputField();
    }

   
    void UpdateScore()
    {
        scoreText.text = "Score: " + score;
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            feedbackText.text = "PAUSED";
            inputText.interactable = false;
            pauseButtonText.text = "RESUME";
        }
        else
        {
            feedbackText.text = "";
            inputText.interactable = true;
            inputText.ActivateInputField();
            pauseButtonText.text = "PAUSE";
        }
    }
void Update()
{
    if (isPaused) return;

    // Play typing sound for each key pressed
    foreach (char c in Input.inputString)
    {
        if (!char.IsControl(c) && typingSound != null) // ignore Backspace / Enter
        {
            typingSound.PlayOneShot(typingSound.clip);
        }
    }
}



    public void GameOver()
    {
        SceneManager.LoadScene("Game Over");
    }
}
