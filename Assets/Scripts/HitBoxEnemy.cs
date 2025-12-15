using UnityEngine;

public class HitBoxEnemy : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Tocó algo: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Tocó al jugador");
            other.GetComponent<RespawnPlayer>().Die();
        }
    }
}

