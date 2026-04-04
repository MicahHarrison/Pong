using UnityEngine;

public class BallSpawner : MonoBehaviour
{

    // A public variable to hold a reference to the prefab
    public GameObject objectToSpawnPrefab;
    public Vector2 spawnPosition = new Vector2(0, 0); // Example: at the origin

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    // A public method to spawn a new object, which can be called from other scripts
    public void SpawnObject()
    {
        // Define the position and rotation for the new object
        Quaternion spawnRotation = Quaternion.identity; // Example: no rotation

        // Instantiate a new copy of the prefab at the specified position and rotation
        GameObject instantiatedObject = Instantiate(objectToSpawnPrefab, spawnPosition, spawnRotation);

        // Give the gameobject a random direction with consistent speed
        Rigidbody2D rb = instantiatedObject.GetComponent<Rigidbody2D>();
        // Random angle in radians excluding top and bottom 15 degrees to prevent straight vertical movement and exclude degrees that would cause the ball to move too horizontally
        float randomAngle = Random.Range(-75f, 75f) * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle));
        float speed = 10f;
        rb.linearVelocity = direction * speed;
    }
}
