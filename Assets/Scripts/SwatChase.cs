using UnityEngine;

public class SwatChase : MonoBehaviour
{
    public Transform player;
    public float followDistance = 8f;
    public float followSpeed = 6f;

    void Update()
    {
        Vector3 targetPosition = player.position - player.forward * followDistance;
        targetPosition.y = transform.position.y;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            player.rotation,
            followSpeed * Time.deltaTime
        );
    }

    public void MoveCloser()
    {
        followDistance -= 2f;

        if (followDistance <= 0f)
        {
            FindObjectOfType<GameManager>().GameOver();
        }
    }
    public void TeleportBehindPlayer()
{
    Vector3 targetPosition = player.position - player.forward * followDistance;

    targetPosition.y = transform.position.y;

    transform.position = targetPosition;
    transform.rotation = player.rotation;
}
}