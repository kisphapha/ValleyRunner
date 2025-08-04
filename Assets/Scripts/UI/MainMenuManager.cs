using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager Instance { get; private set; }

    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI buttonMusicText;
    public TextMeshProUGUI buttonSfxText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
        //DontDestroyOnLoad(gameObject); 
    }
    private void Start()
    {
        if (highScoreText != null)
        {
            var hightScore = PlayerPrefs.GetInt("HighestScore");
            highScoreText.text = "Record : " + hightScore;
        }
        TurnOnMusic(!AudioManager.Instance.musicSource.mute);
        TurnOnSfx(!AudioManager.Instance.sfxSource.mute);
    }
    public void TurnOnSfx(bool isOpen)
    {
        buttonSfxText.text = isOpen ? "SFX : ON" : "SFX : OFF";
    }
    public void TurnOnMusic(bool isOpen)
    {
        buttonMusicText.text = isOpen ? "Music : ON" : "Music : OFF";
    }

    public void ToggleMuteMusic()
    {
        AudioManager.Instance.musicSource.mute = !AudioManager.Instance.musicSource.mute;
        TurnOnMusic(!AudioManager.Instance.musicSource.mute);
    }

    public void ToggleMuteSFX()
    {
        AudioManager.Instance.sfxSource.mute = !AudioManager.Instance.sfxSource.mute;
        TurnOnSfx(!AudioManager.Instance.sfxSource.mute);

    }
    public void Play()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void Quit()
    {
        Application.Quit();   
    }
}
