using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    public float speed = 2f;
    private int currentSpot;
    public Transform[] moveSpots;

    private int currentIndex = 0;
    private int step = 1; // 1 = adelante, -1 = atrás

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetMoveSpots(Transform[] spots)
    {
        moveSpots = spots;

        if (moveSpots.Length == 0) return;

        currentSpot = Random.Range(0, moveSpots.Length);
    }

    void FixedUpdate()
    {
        if (moveSpots == null || moveSpots.Length < 2)
            return;

        float targetX = moveSpots[currentIndex].position.x;
        float dirX = Mathf.Sign(targetX - rb.position.x);

        // Mover solo en X
        rb.linearVelocity = new Vector2(dirX * speed, rb.linearVelocity.y);

        // Girar sprite
        if (spriteRenderer != null && dirX != 0)
            spriteRenderer.flipX = dirX < 0;

        // ¿Llegó al point?
        if (Mathf.Abs(rb.position.x - targetX) < 0.05f)
        {
            currentIndex += step;

            // Rebotar en extremos
            if (currentIndex >= moveSpots.Length)
            {
                currentIndex = moveSpots.Length - 2;
                step = -1;
            }
            else if (currentIndex < 0)
            {
                currentIndex = 1;
                step = 1;
            }
        }
    }

    public void Die()
    {
        // Aquí puedes poner animación, sonido, puntos, etc.
        Destroy(gameObject);
    }
}

