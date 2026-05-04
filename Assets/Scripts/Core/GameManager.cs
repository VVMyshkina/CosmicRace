using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public float LevelTime { get; private set; }
    public bool IsGameActive { get; private set; }

    private FuelSystem _fuelSystem;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        _fuelSystem = FindAnyObjectByType<FuelSystem>();
        IsGameActive = true;
        LevelTime = 0f;
    }

    void Update()
    {
        if (IsGameActive)
            LevelTime += Time.deltaTime;
    }

    public void OnPlayerDeath()
    {
        if (!IsGameActive) return;
        IsGameActive = false;

        var hud = FindAnyObjectByType<HUDController>();
        if (hud != null)
            hud.ShowResult(false, 0, LevelTime);
    }

    public void OnLevelComplete()
    {
        if (!IsGameActive) return;
        IsGameActive = false;

        float fuel = _fuelSystem != null ? _fuelSystem.CurrentFuel : 0f;
        int score = Mathf.Max(0, (int)(fuel * 100) - (int)(LevelTime * 10));

        var hud = FindAnyObjectByType<HUDController>();
        if (hud != null)
            hud.ShowResult(true, score, LevelTime);
    }

    public void RetryLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        string current = SceneManager.GetActiveScene().name;
        string next = current switch
        {
            "Level_01" => "Level_02",
            "Level_02" => "Level_03",
            _          => "MainMenu",
        };
        SceneManager.LoadScene(next);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
