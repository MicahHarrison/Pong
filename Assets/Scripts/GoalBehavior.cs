using UnityEngine;
using TMPro;

public class GoalBehavior : MonoBehaviour
{
    // A public variable to hold a reference to the prefab
    public GameObject objectToSpawnPrefab;
    public Vector2 spawnPosition = new Vector2(0, 0); // Example: at the origin
    public bool isLeftGoal = true; // Set to true for left goal, false for right goal

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check for collision with the ball
        if (collision.gameObject.CompareTag("Ball"))
        {
            // A goal has been scored, handle the logic here (e.g., update score, reset ball position)
            Debug.Log("Goal scored!");
            // Notify GameManager
            GameManager.Instance.ScoreGoal(isLeftGoal);
            // Destroy the ball and respawn at original position
            Destroy(collision.gameObject);
            // check if game over before spawning new ball
            if (GameManager.Instance.isGameOver)
            {
                return; // Don't spawn a new ball if the game is over
            }
            GameObject instantiatedObject = Instantiate(objectToSpawnPrefab, spawnPosition, Quaternion.identity);
            Rigidbody2D rb = instantiatedObject.GetComponent<Rigidbody2D>();
            float randomAngle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle));
            float speed = 10f;
            rb.linearVelocity = direction * speed;
        }
    }
}
