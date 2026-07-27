using UnityEngine;

public class PlayerObstacleHit : MonoBehaviour
{
    private int hitCount = 0;
    public SwatChase swatChase;
    public int maxHits = 3;
    public AudioClip swatWarningSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            hitCount++;

            audioSource.Play();

            swatChase.MoveCloser();
            audioSource.PlayOneShot(swatWarningSound);

            Debug.Log("Hit obstacle: " + hitCount);

            if (hitCount >= maxHits)
            {
                Debug.Log("Game Over");
            }
        }
    }
}