using UnityEngine;

public class BallBehavior : MonoBehaviour
{
    // A public variable to hold a reference to the audio clip
    public AudioClip ballHitSound;
    private AudioSource audioSource;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        audioSource.PlayOneShot(ballHitSound);
    }
}
