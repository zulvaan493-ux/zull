using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
            GameManager.Instance.GameOver();
    }
}
