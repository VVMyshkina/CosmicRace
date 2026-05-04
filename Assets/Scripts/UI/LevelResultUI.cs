using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI fuelScoreText;
    [SerializeField] private TextMeshProUGUI timeScoreText;
    [SerializeField] private TextMeshProUGUI totalScoreText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button nextLevelButton;

    void Awake()
    {
        if (retryButton != null)
            retryButton.onClick.AddListener(() => GameManager.Instance?.RetryLevel());
        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(() => GameManager.Instance?.NextLevel());
    }

    public void Setup(bool won, int score, float time)
    {
        if (titleText != null)
            titleText.text = won ? "УРОВЕНЬ ПРОЙДЕН!" : "АВАРИЯ!";

        if (fuelScoreText != null)
        {
            float fuel = FindAnyObjectByType<FuelSystem>()?.CurrentFuel ?? 0f;
            fuelScoreText.text = $"Топливо: +{(int)(fuel * 100)}";
        }

        if (timeScoreText != null)
            timeScoreText.text = $"Время: -{(int)(time * 10)}";

        if (totalScoreText != null)
            totalScoreText.text = $"Счёт: {score}";

        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(won);
    }
}
