using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    public bool isLeftDoor;
    public AnomalyManager manager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            manager.CheckAnswer(isLeftDoor);
        }
    }
}
