using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    // A public variable to hold a reference to the prefab
    public GameObject objectToSpawnPrefab;
    // Level number to determine player type (0 = human, 1 = easy AI, 2 = medium AI, 3 = hard AI)
    public int leftPlayerLevel = 0;
    public int rightPlayerLevel = 0;
    public Vector2 leftPlayerSpawnPosition = new Vector2(-7, 0); // Example: left side of the screen
    public Vector2 rightPlayerSpawnPosition = new Vector2(7, 0); // Example: right side of the screen
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SpawnPlayers()
    {
        // Destroy any existing players before spawning new ones (e.g., after a goal is scored)
        GameObject[] existingPlayers = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in existingPlayers)
        {
            Debug.Log($"Destroying existing player: {player.name}");
            Destroy(player);
        }
        // Spawn left player
        SpawnPlayer(leftPlayerSpawnPosition, true, leftPlayerLevel);
        // Spawn right player
        SpawnPlayer(rightPlayerSpawnPosition, false, rightPlayerLevel);
    }

    void SpawnPlayer(Vector2 spawnPosition, bool isLeftPlayer, int playerLevel)
    {
        GameObject player = Instantiate(objectToSpawnPrefab, spawnPosition, Quaternion.identity);
        player.name = isLeftPlayer ? "LeftPlayer" : "RightPlayer";
        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        bool isAI = playerLevel != 0;
        playerMovement.SetupPlayer(isLeftPlayer, isAI, playerLevel);
    }
}
