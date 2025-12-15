using UnityEngine;

public class RespawnPlayer : MonoBehaviour
{
    public Transform respawnPoint;

    public void Die()
    {
        Debug.Log("Jugador murió");
        transform.position = respawnPoint.position;
    }
}
