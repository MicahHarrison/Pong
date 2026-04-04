using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb; // Reference to player's Rigidbody.
    private BoxCollider2D boxCollider; // Reference to player's BoxCollider2D.
    public float moveSpeed = 7f; // Speed at which the player moves.
    public float collisionBuffer = 0.1f; // Small buffer to prevent clipping - increased to account for collider sizes
    public bool isLeftPlayer = true; // Flag to determine if this is the left or right player
    public bool isAIPlayer = false; // Flag to determine if this player is controlled by AI
    public int AIlevel = 1; // AI difficulty level (1 = easy, 2 = medium, 3 = hard)
    public float ballRange; // Range within which the AI will respond to the ball
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log($"[{gameObject.name}] PlayerMovement.Start() called - isLeftPlayer={isLeftPlayer}, isAIPlayer={isAIPlayer}, AIlevel={AIlevel}");
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    public void SetupPlayer(bool isLeft, bool isAI, int aiLevel)
    {
        isLeftPlayer = isLeft;
        isAIPlayer = isAI;
        AIlevel = aiLevel;

        // Adjust ball range based on AI level
        if (isAIPlayer)
        {
            switch (AIlevel)
            {
                case 1:
                    ballRange = 3f; // Easy: only respond when ball is close
                    break;
                case 2:
                    ballRange = 5f; // Medium: respond at moderate distance
                    break;
                case 3:
                    ballRange = 7f; // Hard: respond from far away
                    break;
                default:
                    ballRange = 5f; // Default to medium if invalid level
                    break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        //UnityEngine.Debug.Log("PlayerController Update called"); // Log update calls for debugging.
    }

    private void FixedUpdate()
    {
        if (rb == null || boxCollider == null)
        {
            return;
        }

        Vector2 moveInput = Vector2.zero;
        // If player is left player, use W/S for movement. If player is right player, useUp/Down arrows for movement.
        if (isLeftPlayer && !isAIPlayer)
        {
            if (Keyboard.current.wKey.isPressed) moveInput.y = 1f;
            if (Keyboard.current.sKey.isPressed) moveInput.y = -1f;
        }
        else if (!isLeftPlayer && !isAIPlayer)
        {
            if (Keyboard.current.upArrowKey.isPressed) moveInput.y = 1f;
            if (Keyboard.current.downArrowKey.isPressed) moveInput.y = -1f;
        }
        else if (isAIPlayer)
        {
            // Simple AI: Move towards the ball's y position
            GameObject ball = GameObject.FindGameObjectWithTag("Ball");
            if (ball != null)
            {
                // check if ball is moving towards the AI player and within range before moving
                Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();
                Vector2 ballPosition = ball.transform.position;
                Vector2 playerPosition = transform.position;
                float distanceToBall = Vector2.Distance(playerPosition, ballPosition);
                if (distanceToBall <= ballRange && ((isLeftPlayer && ballRb.linearVelocity.x < 0) || (!isLeftPlayer && ballRb.linearVelocity.x > 0)))
                {
                    float ballY = ball.transform.position.y;
                    float playerY = transform.position.y;
                    // If ai level is 1, add some randomness to movement to make it less perfect
                    if (AIlevel == 1)
                    {
                        float randomOffset = Random.Range(-0.5f, 0.5f);
                        ballY += randomOffset;
                        if (ballY > playerY) moveInput.y = 1f;
                        else if (ballY < playerY) moveInput.y = -1f;
                    }
                    // If ai level is 2, move normally
                    if (AIlevel == 2)
                    {
                        if (ballY > playerY) moveInput.y = 1f;
                        else if (ballY < playerY) moveInput.y = -1f;
                    }
                    // If ai level is 3, predict where the ball will be based on its current velocity and move towards that point
                    if (AIlevel == 3)
                    {
                        float timeToReachPaddle = Mathf.Abs((playerPosition.x - ballPosition.x) / ballRb.linearVelocity.x);
                        float predictedBallY = ballPosition.y + ballRb.linearVelocity.y * timeToReachPaddle;
                        if (predictedBallY > playerY) moveInput.y = 1f;
                        else if (predictedBallY < playerY) moveInput.y = -1f;
                    }
                }
            }
        }
        // Only move if there's input
        if (moveInput != Vector2.zero)
        {
            // Use raycast from the paddle's edge in the direction of movement to detect walls.
            Vector2 moveDirection = moveInput.normalized;
            float distance = moveSpeed * Time.fixedDeltaTime;
            Vector2 boxSize = boxCollider.size;
            Vector2 boxOrigin = rb.position + (Vector2)boxCollider.offset;
            int layerMask = LayerMask.GetMask("Borders"); // Only check borders layer for walls
            Vector2 rayOrigin;
            if (moveDirection.y > 0)
            {
                // Moving up: cast from top edge
                rayOrigin = boxOrigin + Vector2.up * boxSize.y;
            }
            else if (moveDirection.y < 0)
            {
                // Moving down: cast from bottom edge
                rayOrigin = boxOrigin + Vector2.down * boxSize.y;
            }
            else
            {
                rayOrigin = boxOrigin; // No movement
            }
            float rayDistance = 100f; // Large distance to detect walls ahead
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, moveDirection, rayDistance, layerMask);
            if (hit.collider != null && ((moveDirection.y > 0 && hit.collider.name == "TopWall") || (moveDirection.y < 0 && hit.collider.name == "BottomWall")))
            {
                // A collision will happen with the wall in the direction of movement; move up to the minimum of intended distance or hit distance minus buffer
                float moveAmount = Mathf.Min(distance, Mathf.Max(0, hit.distance - collisionBuffer));
                rb.MovePosition(rb.position + moveDirection * moveAmount);
            }
            else
            {
                // Path is clear or hit is not the relevant wall
                rb.MovePosition(rb.position + moveDirection * distance);
            }
        }
    }
}
