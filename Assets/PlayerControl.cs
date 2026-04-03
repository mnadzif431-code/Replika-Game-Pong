using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    private Rigidbody2D rb;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() {
        float move = 0;
        if (Input.GetKey(KeyCode.W)) move = 1;
        else if (Input.GetKey(KeyCode.S)) move = -1;
        
        rb.velocity = new Vector2(0, move * speed);
    }
}