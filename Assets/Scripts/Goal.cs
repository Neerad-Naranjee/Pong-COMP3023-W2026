using UnityEngine;

public class Goal : MonoBehaviour
{
    public bool isLeftGoal = true;
    public GameManager gameManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;

        if (isLeftGoal)
            gameManager.RightPlayerScored();
        else
            gameManager.LeftPlayerScored();
    }
}
