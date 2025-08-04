using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static UIManager Instance { get; private set; }

    public AmmoUI ammoUI;
    public HealthBarUI healthBarUI;

    [Header("Reload UI")]
    public GameObject reloadUI;
    public Image reloadProgressBar;
    public TextMeshProUGUI reloadText; // or TMP_Text if using TMP

    [Header("Game Over")]
    public GameObject gameOverUI;
    public TextMeshProUGUI gameOverScore;
    public TextMeshProUGUI gameOverHighestScore;
    public AudioClip gameOverClip;

    [Header("Score")]
    public TextMeshProUGUI scoreText;

    [Header("Pause")]
    public GameObject pauseUI;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(gameObject); 
    }

    void Start()
    {
        Init();
    }

    public void Init()
    {
        ammoUI.Init(); // initialize bullet icons at start
        healthBarUI.Init();
        HideReloadUI();
        gameOverUI.SetActive(false);
        pauseUI.SetActive(false);
    }

    public void ShowReloadUI()
    {
        ammoUI.gameObject.SetActive(false);
        reloadUI.SetActive(true);
        reloadProgressBar.fillAmount = 0f;
    }

    public void HideReloadUI()
    {
        reloadUI.SetActive(false);
        ammoUI.gameObject.SetActive(true);
    }

    public void UpdateReloadProgress(float progress)
    {
        reloadProgressBar.fillAmount = progress;
    }
    public void UpdateScoreText(int score)
    {
        scoreText.SetText(score.ToString());
    }
    public void GameOver(float delay)
    {
        ScoreManager.Instance.UpdateHighestScore();
        StartCoroutine(GameOverCoroutine(delay));
    }

    public void Pause(bool isPause)
    {
        Time.timeScale = isPause ? 0f : 1f;
        pauseUI.SetActive(isPause);
    }

    public void Unpause()
    {
        Pause(false);
    }

    public void Restart()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void GotoMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    IEnumerator GameOverCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        AudioManager.Instance.PlaySFX(gameOverClip);
        gameOverUI.SetActive(true);
        gameOverScore.SetText("Your score : " + scoreText.text);

        var highestScore = PlayerPrefs.GetInt("HighestScore");
        gameOverHighestScore.SetText("Highest Score : " + highestScore.ToString());
    }
}
