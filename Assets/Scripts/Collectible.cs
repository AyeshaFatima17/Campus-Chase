using UnityEngine;
using System.Collections;

public class Collectible : MonoBehaviour
{
    public int scoreValue = 10;
    public float respawnTime = 10f;

    private Renderer[] renderers;
    private Collider collectibleCollider;

    void Start()
    {
        renderers = GetComponentsInChildren<Renderer>();
        collectibleCollider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance.AddScore(scoreValue);
            StartCoroutine(RespawnCollectible());
        }
    }

    IEnumerator RespawnCollectible()
    {
        foreach (Renderer r in renderers)
            r.enabled = false;

        collectibleCollider.enabled = false;

        yield return new WaitForSeconds(respawnTime);

        foreach (Renderer r in renderers)
            r.enabled = true;

        collectibleCollider.enabled = true;
    }
}