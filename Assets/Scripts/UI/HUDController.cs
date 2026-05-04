using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Fuel Bar (top-left)")]
    [SerializeField] private Slider fuelBar;
    [SerializeField] private Image fuelFill;

    [Header("Timer (top-center)")]
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Speedometer (bottom-left)")]
    [SerializeField] private Image speedArc;       // radial fill image
    [SerializeField] private TextMeshProUGUI speedValueText;

    [Header("Gravity Indicator (top-right)")]
    [SerializeField] private GameObject gravityIndicator;

    [Header("Result Panel")]
    [SerializeField] private LevelResultUI resultPanel;

    private FuelSystem _fuelSystem;
    private ShipController _ship;
    private int _gravityCount;

    static readonly Color FuelFull  = new Color(0.2f, 1f, 0.4f);
    static readonly Color FuelLow   = new Color(1f, 0.2f, 0.1f);

    void Start()
    {
        _fuelSystem = FindAnyObjectByType<FuelSystem>();
        _ship       = FindAnyObjectByType<ShipController>();

        if (_fuelSystem != null)
        {
            _fuelSystem.OnFuelChanged += UpdateFuelBar;
            _fuelSystem.OnFuelEmpty   += ShowFuelWarning;
            UpdateFuelBar(_fuelSystem.CurrentFuel, _fuelSystem.MaxFuel);
        }

        if (gravityIndicator != null) gravityIndicator.SetActive(false);
        if (resultPanel     != null) resultPanel.gameObject.SetActive(false);
    }

    void Update()
    {
        // Timer
        if (timerText != null && GameManager.Instance != null)
            timerText.text = FormatTime(GameManager.Instance.LevelTime);

        // Speedometer
        if (_ship != null && _ship.gameObject.activeSelf)
        {
            float speed = _ship.Rb.linearVelocity.magnitude;
            float t = Mathf.Clamp01(speed / _ship.MaxSpeed);

            if (speedArc != null)
                speedArc.fillAmount = Mathf.Lerp(speedArc.fillAmount, t, Time.deltaTime * 6f);

            if (speedValueText != null)
                speedValueText.text = $"{speed:F1}";
        }
    }

    void UpdateFuelBar(float current, float max)
    {
        if (fuelBar  != null) fuelBar.value = max > 0f ? current / max : 0f;
        if (fuelFill != null) fuelFill.color = Color.Lerp(FuelLow, FuelFull, fuelBar != null ? fuelBar.value : 1f);
    }

    void ShowFuelWarning()
    {
        if (timerText != null) timerText.color = new Color(1f, 0.4f, 0.1f);
    }

    public void SetGravityIndicator(bool enter)
    {
        _gravityCount = Mathf.Max(0, _gravityCount + (enter ? 1 : -1));
        if (gravityIndicator != null) gravityIndicator.SetActive(_gravityCount > 0);
    }

    public void ShowResult(bool won, int score, float time)
    {
        if (resultPanel != null)
        {
            resultPanel.gameObject.SetActive(true);
            resultPanel.Setup(won, score, time);
        }
    }

    static string FormatTime(float t) => $"{(int)(t / 60):D2}:{t % 60:00.0}";

    void OnDestroy()
    {
        if (_fuelSystem != null)
        {
            _fuelSystem.OnFuelChanged -= UpdateFuelBar;
            _fuelSystem.OnFuelEmpty   -= ShowFuelWarning;
        }
    }
}
