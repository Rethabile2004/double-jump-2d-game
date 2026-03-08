using UnityEngine;
using UnityEngine.SceneManagement;

// Student Number: 222052986
// Mechanic: If the player falls and touches the death zone, the game resets.

public class DeathZoneController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}