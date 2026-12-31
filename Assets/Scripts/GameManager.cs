using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public UIManager ui;
    public bool IsPlaying { get; private set; }
    public bool IsGameOver { get; private set; }
    public int Score { get; private set; }
    static bool startImmediately;

    void Awake() { Instance = this; }

    void Start()
    {
        if (startImmediately) { startImmediately = false; StartGame(); }
        else ui.ShowMenu();
    }

    public void StartGame()
    {
        Score = 0;
        IsGameOver = false;
        IsPlaying = true;
        ui.ShowGame();
        ui.SetScore(Score);
    }

    public void AddScore(int value)
    {
        if (!IsPlaying) return;
        Score += value;
        ui.SetScore(Score);
    }

    public void GameOver()
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        IsGameOver = true;
        ui.ShowGameOver(Score);
    }

    public void Restart() { startImmediately = true; Reload(); }
    public void BackToMenu() { startImmediately = false; Reload(); }
    void Reload() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
}
