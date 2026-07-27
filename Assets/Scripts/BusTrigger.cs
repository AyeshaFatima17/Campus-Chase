using UnityEngine;

public class BusTrigger : MonoBehaviour
{
    public BusMovement bus;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bus.moveBus = true;
        }
    }
}