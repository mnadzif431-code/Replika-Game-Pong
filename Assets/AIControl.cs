using UnityEngine;

public class AIControl : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private Transform ball;
    [SerializeField] private float yLimit = 4.2f; // Sesuaikan dengan tinggi gawang lu
    private Rigidbody2D rb;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate() {
        if (ball == null) return;

        float targetY = ball.position.y;
        float moveDir = 0;

        if (targetY > transform.position.y + 0.2f) moveDir = 1;
        else if (targetY < transform.position.y - 0.2f) moveDir = -1;

        // Cek limit gawang biar nggak nembus
        if ((transform.position.y >= yLimit && moveDir > 0) || 
            (transform.position.y <= -yLimit && moveDir < 0)) {
            moveDir = 0;
        }

        rb.velocity = new Vector2(0, moveDir * speed);
    }
}