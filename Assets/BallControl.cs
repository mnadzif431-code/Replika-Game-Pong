using UnityEngine;

public class BallControl : MonoBehaviour
{
    [SerializeField] private float speed = 7f;
    private Rigidbody2D rb;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    public void ResetBall() {
        rb.velocity = Vector2.zero;
        transform.position = Vector2.zero;
        Invoke("Launch", 1f); // Kasih delay 1 detik biar pemain siap
    }

    private void Launch() {
        float x = Random.Range(0, 2) == 0 ? -1 : 1;
        float y = Random.Range(0, 2) == 0 ? -1 : 1;
        rb.velocity = new Vector2(x * speed, y * speed);
    }
}