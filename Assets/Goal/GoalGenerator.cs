using TMPro;
using UnityEngine;

public class GoalGenerator : MonoBehaviour
{
    public static GoalGenerator instance;
    [SerializeField] private int numberOfGoals = 4;
    [SerializeField] GameObject goalToSpawn;
    [SerializeField] float maxTimerSecs = 180f;

    [SerializeField] private TMP_Text counterText;
    [SerializeField] private TMP_Text maxCounterText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameOverScreen gameOverScreen;
    [SerializeField] private WinScreen winScreen;

    private int currentGoalCounter = 0;
    private float currentTimerSecs;
    private bool GameOver = false;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        SpawnGoals();
        maxCounterText.text = numberOfGoals.ToString();
        counterText.text = currentGoalCounter.ToString();
        currentTimerSecs = maxTimerSecs;
    }

    private void Update()
    {
        TimerCountdown();
    }

    private void SpawnGoals()
    {
        for (int i = 0; i < numberOfGoals; i++)
        {
            Instantiate(goalToSpawn, AStarManager.instance.FindRandomNode().transform);
        }
    }

    private void TimerCountdown()
    {
        if (GameOver)
            return;
        currentTimerSecs -= Time.deltaTime;
        int minutes = Mathf.FloorToInt(currentTimerSecs / 60);
        int seconds = Mathf.FloorToInt(currentTimerSecs % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (currentTimerSecs <= 0)
        {
            LoseGame();
        }
    }

    public void CollectGoal()
    {
        currentGoalCounter++;
        counterText.text = currentGoalCounter.ToString();
        if (currentGoalCounter >= numberOfGoals)
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        if (!GameOver)
        {
            Cursor.visible = true;
            GameOver = true;
            winScreen.Setup();
        }
    }

    public void PlayerLost()
    {
        LoseGame();
    }

    private void LoseGame()
    {
        if (!GameOver)
        {
            GameOver = true;
            Cursor.visible = true;
            gameOverScreen.Setup(numberOfGoals - currentGoalCounter);
        }
    }
}
