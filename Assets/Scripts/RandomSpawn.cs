using UnityEngine;

public class RandomSpawn : MonoBehaviour
{
    public Transform[] spawnPoints;
    public float respawnTime = 20f;

    private PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();

        TeleportToRandomSpawn();

        InvokeRepeating(nameof(TeleportToRandomSpawn), respawnTime, respawnTime);
    }

    void TeleportToRandomSpawn()
    {
        if (spawnPoints.Length == 0) return;

        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform spawn = spawnPoints[randomIndex];

        transform.position = spawn.position;
        transform.rotation = spawn.rotation;

        SwatChase swat = FindObjectOfType<SwatChase>();

if (swat != null)
{
    swat.TeleportBehindPlayer();
}

        if (playerMovement != null)
        {
            playerMovement.ResetCenterPosition();
        }

        Debug.Log("Teleported to: " + spawn.name);
    }
}