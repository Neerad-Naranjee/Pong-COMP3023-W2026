using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public BallController ball;

    private int leftScore = 0;
    private int rightScore = 0;

    void Start()
    {
        UpdateUI();
    }

    public void LeftPlayerScored()
    {
        leftScore++;
        UpdateUI();
        ball.ResetAndLaunch();
    }

    public void RightPlayerScored()
    {
        rightScore++;
        UpdateUI();
        ball.ResetAndLaunch();
    }

    void UpdateUI()
    {
        scoreText.text = $"{leftScore} : {rightScore}";
    }
}
