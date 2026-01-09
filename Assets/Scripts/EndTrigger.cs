using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {      
        if (other.tag == "Player")
        {
            Object.FindFirstObjectByType<GameManager>().CompleteLevel();
        }
    }
}   
