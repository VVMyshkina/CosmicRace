using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelManager : MonoBehaviour
{
    [Header("Tutorial Hints")]
    [SerializeField] private GameObject hintsPanel;
    [SerializeField] private float hintDuration = 5f;

    void Start()
    {
        if (hintsPanel != null)
            Invoke(nameof(HideHints), hintDuration);
    }

    void HideHints()
    {
        if (hintsPanel != null)
            hintsPanel.SetActive(false);
    }
}
