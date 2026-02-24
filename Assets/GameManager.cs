using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public static int PlayerScore1 = 0;
    public static int PlayerScore2 = 0;

    public Text scoreText;
    public Text winText;
    public Button restartButton;

    private BallControl ball;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ball = GameObject.FindGameObjectWithTag("Ball")
                         .GetComponent<BallControl>();

        restartButton.onClick.AddListener(RestartGame);

        UpdateScoreUI();
        winText.gameObject.SetActive(false);
    }

    public static void Score(string wallID)
    {
        if (wallID == "Gol1")
            PlayerScore1++;
        else if (wallID == "Gol2")
            PlayerScore2++;

        Instance.UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        scoreText.text = PlayerScore1 + " : " + PlayerScore2;

        if (PlayerScore1 == 10)
        {
            winText.text = "PLAYER ONE WINS";
            winText.gameObject.SetActive(true);
            ball.ResetBall();
        }
        else if (PlayerScore2 == 10)
        {
            winText.text = "PLAYER TWO WINS";
            winText.gameObject.SetActive(true);
            ball.ResetBall();
        }
    }

    void RestartGame()
    {
        PlayerScore1 = 0;
        PlayerScore2 = 0;

        winText.gameObject.SetActive(false);
        UpdateScoreUI();

        ball.RestartFromCenter();
    }
}