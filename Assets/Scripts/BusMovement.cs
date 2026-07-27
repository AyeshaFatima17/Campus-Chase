using UnityEngine;

public class BusMovement : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;
    public float speed = 10f;

    public bool moveBus = false;

    void Start()
    {
        transform.position = startPoint.position;
    }

    void Update()
    {
        if (moveBus)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                endPoint.position,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, endPoint.position) < 0.1f)
            {
                transform.position = startPoint.position;
                moveBus = false;
            }
        }
    }
}