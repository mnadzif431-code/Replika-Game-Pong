using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Buat restart

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI playerText;
    [SerializeField] private TextMeshProUGUI aiText;
    [SerializeField] private TextMeshProUGUI centerText;

    [Header("References")]
    [SerializeField] private BallControl ballControl;

    private int playerScore = 0, aiScore = 0;
    private bool isStarted = false;

    void Start() {
        Time.timeScale = 1;
        centerText.text = "Press SPACE to Start";
        centerText.gameObject.SetActive(true);
    }

    void Update() {
        if (!isStarted && Input.GetKeyDown(KeyCode.Space)) {
            isStarted = true;
            centerText.gameObject.SetActive(false);
            ballControl.ResetBall();
        }
        
        // Bonus: Restart kalau udah beres
        if (Time.timeScale == 0 && Input.GetKeyDown(KeyCode.R)) {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void PlayerGoal() {
        playerScore++;
        playerText.text = playerScore.ToString();
        CheckWinner();
    }

    public void AIGoal() {
        aiScore++;
        aiText.text = aiScore.ToString();
        CheckWinner();
    }

    private void CheckWinner() {
        if (playerScore >= 11 || aiScore >= 11) {
            string winner = playerScore >= 11 ? "Gokil, Bang!" : "Cupu, Kalah sama Bot!";
            centerText.text = winner + "\nPress R to Restart";
            centerText.gameObject.SetActive(true);
            Time.timeScale = 0;
        } else {
            ballControl.ResetBall();
        }
    }
}