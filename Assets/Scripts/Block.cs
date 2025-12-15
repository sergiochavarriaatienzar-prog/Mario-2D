using UnityEngine;

public class Block : MonoBehaviour
{
    public float bumpHeight = 0.2f;
    public float bumpSpeed = 8f;
    public LayerMask enemyLayer;

    private Vector3 startPos;
    private bool isBumping = false;

    void Start()
    {
        startPos = transform.position;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Golpe desde abajo
        if (collision.contacts[0].normal.y > 0.5f)
        {
            if (!isBumping)
                StartCoroutine(Bump());
        }
    }

    System.Collections.IEnumerator Bump()
    {
        isBumping = true;

        Vector3 upPos = startPos + Vector3.up * bumpHeight;

        // Subir
        while (Vector3.Distance(transform.position, upPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                upPos,
                bumpSpeed * Time.deltaTime
            );
            yield return null;
        }

        // Detectar enemigo arriba
        Collider2D enemy = Physics2D.OverlapBox(
            transform.position + Vector3.up * 0.5f,
            new Vector2(0.9f, 0.3f),
            0,
            enemyLayer
        );

        if (enemy != null)
        {
            EnemyScript enemyScript = enemy.GetComponent<EnemyScript>();
            if (enemyScript != null)
            {
                enemyScript.Die();
            }
        }

        // Bajar
        while (Vector3.Distance(transform.position, startPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                startPos,
                bumpSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.position = startPos;
        isBumping = false;
    }

    // Para ver la caja en escena
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            transform.position + Vector3.up * 0.5f,
            new Vector3(0.9f, 0.3f, 0)
        );
    }
}
