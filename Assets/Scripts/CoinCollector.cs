using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!GameManager.Instance.IsPlaying) return;
        if (other.GetComponent<CoinRotation>() == null) return;

        other.enabled = false;          // cegah koin terhitung dua kali
        GameManager.Instance.AddScore(1);
        Destroy(other.gameObject);
    }
}
