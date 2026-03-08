using UnityEngine;

// Student Number: 222052986
// Mechanic: Player collects coin when touching them.

public class CoinController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}