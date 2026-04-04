using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int leftPlayerScore = 0;
    public int rightPlayerScore = 0;
    // Take in scoring canvas elements for score display
    public Canvas scoringCanvas;
    // Take in starting canvas elements for starting countdown
    public Canvas startingCanvas;
    // Take in game over canvas elements for game over display
    public Canvas gameOverCanvas;
    public bool isGameOver = false;
    public bool isGameOn = false;
    private TextMeshProUGUI gameOverText;
    private TextMeshProUGUI leftScoreText;
    private TextMeshProUGUI rightScoreText;
    private TextMeshProUGUI startingCountdownText;
    public AudioClip scoreSound;
    public AudioClip gameOverSound;
    private AudioSource audioSource;

    public int gameOverScore = 1; // Score at which the game ends and a winner is declared

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            ResetScores();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateScoreDisplay();
        // Hide game over text at the start of the game
        gameOverText = gameOverCanvas.transform.Find("Winner").GetComponent<TextMeshProUGUI>();
        leftScoreText = scoringCanvas.transform.Find("LeftScore").GetComponent<TextMeshProUGUI>();
        rightScoreText = scoringCanvas.transform.Find("RightScore").GetComponent<TextMeshProUGUI>();
        startingCountdownText = startingCanvas.transform.Find("Countdown").GetComponent<TextMeshProUGUI>();
        GameStart();
    }

    private void GameStart()
    {
        Debug.Log("GameManager: Starting new game...");
        ResetScores();
        gameOverCanvas.gameObject.SetActive(false);
        isGameOn = false;
        isGameOver = false;
        StartCoroutine(StartingCountdown());
    }

    private IEnumerator StartingCountdown()
    {
        startingCanvas.gameObject.SetActive(true);
        int countdown = 3;
        while (countdown > 0)
        {
            // Update the countdown text "Starting in..." and wait for 1 second
            startingCountdownText.text = $"Starting in... {countdown}";
            yield return new WaitForSeconds(1f);
            countdown--;
        }
        startingCountdownText.text = "Go!";
        yield return new WaitForSeconds(1f);
        startingCanvas.gameObject.SetActive(false);
        isGameOn = true;
        // Spawn the first ball at the start of the game
        BallSpawner spawner = FindAnyObjectByType<BallSpawner>();
        spawner.SpawnObject();
        // Spawn the players at the start of the game
        PlayerSpawner playerSpawner = FindAnyObjectByType<PlayerSpawner>();
        playerSpawner.SpawnPlayers();
    }

    public void ScoreGoal(bool isLeftGoal)
    {
        audioSource.PlayOneShot(scoreSound);
        if (isLeftGoal)
        {
            rightPlayerScore++;
        }
        else
        {
            leftPlayerScore++;
        }
        UpdateScoreDisplay();
    }

    public void ResetScores()
    {
        leftPlayerScore = 0;
        rightPlayerScore = 0;
        UpdateScoreDisplay();
    }

    // Method to reset the game scene and start a new round after a goal is scored
    public void ResetGame()
    {
        GameStart();
    }

    private void UpdateScoreDisplay()
    {
        if (leftScoreText != null)
        {
            leftScoreText.text = leftPlayerScore.ToString();
        }
        if (rightScoreText != null)
        {
            rightScoreText.text = rightPlayerScore.ToString();
        }
        CheckforGameOver();
    }

    private void CheckforGameOver()
    {
        if (leftPlayerScore >= gameOverScore)
        {
            gameOverText.text = "Left Player Wins!";
            GameOver();
        }
        else if (rightPlayerScore >= gameOverScore)
        {
            gameOverText.text = "Right Player Wins!";
            GameOver();
        }
    }

    private void GameOver()
    {
        // Play game over sound
        audioSource.PlayOneShot(gameOverSound);
        // Implement game over logic here (e.g., display winner, reset game)
        isGameOver = true;
        isGameOn = false;
        // Unhide game over text, disable player controls, etc.
        gameOverCanvas.gameObject.SetActive(true);
        ResetScores();
    }
}