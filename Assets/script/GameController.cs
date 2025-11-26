using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameController : MonoBehaviour
{
    public enum Choice { Rock = 0, Paper = 1, Scissors = 2 }

    [Header("Images")]
    public Image playerImage;
    public Image computerImage;

    [Header("Score Text")]
    public TMP_Text playerScoreText;
    public TMP_Text computerScoreText;
    public TMP_Text resultText;

    [Header("Sprites")]
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorsSprite;

    int playerScore = 0;
    int computerScore = 0;

    public void PlayerChoose(int choice)
    {
        Choice player = (Choice)choice;
        Choice computer = (Choice)Random.Range(0, 3);

        playerImage.sprite = GetSprite(player);
        computerImage.sprite = GetSprite(computer);

        CheckWinner(player, computer);
        UpdateScoreUI();
    }

    void CheckWinner(Choice player, Choice computer)
    {
        if (player == computer)
        {
            resultText.text = "Tie!";
            return;
        }

        if (
            (player == Choice.Rock && computer == Choice.Scissors) ||
            (player == Choice.Paper && computer == Choice.Rock) ||
            (player == Choice.Scissors && computer == Choice.Paper)
        )
        {
            playerScore++;
            resultText.text = "You Win!";
        }
        else
        {
            computerScore++;
            resultText.text = "Computer Wins!";
        }
    }

    Sprite GetSprite(Choice choice)
    {
        switch (choice)
        {
            case Choice.Rock: return rockSprite;
            case Choice.Paper: return paperSprite;
            case Choice.Scissors: return scissorsSprite;
        }
        return null;
    }

    void UpdateScoreUI()
    {
        playerScoreText.text = playerScore.ToString();
        computerScoreText.text = computerScore.ToString();
    }
}
