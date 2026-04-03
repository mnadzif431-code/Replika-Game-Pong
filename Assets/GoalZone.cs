using UnityEngine;

public class GoalZone : MonoBehaviour
{
    [SerializeField] private bool isPlayerGoal;
    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            if (gameManager != null)
            {
                if (isPlayerGoal) gameManager.PlayerGoal();
                else gameManager.AIGoal();
            }
            else
            {
                Debug.LogError("Woi, objek GameManager belum ada di Hierarchy!");
            }
        }
    }
}