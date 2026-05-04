using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    // Ссылки заполняются через SetupMainMenu — работают без Find
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    void Awake()
    {
        if (playButton != null)
            playButton.onClick.AddListener(OnPlay);
        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuit);
    }

    void OnPlay()
    {
        if (Application.CanStreamedLevelBeLoaded("Level_01"))
            SceneManager.LoadScene("Level_01");
        else
            Debug.LogError("[Menu] Level_01 not in Build Settings! Run OrbitDrift → Add All Scenes to Build Settings");
    }

    void OnQuit() => Application.Quit();
}
