using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    //public float World
    public int Score { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
    
    public void GainScore(int score)
    {
        Score += score;
        UIManager.Instance.UpdateScoreText(Score);
    }

    public void UpdateHighestScore()
    {
        var highestScore = PlayerPrefs.GetInt("HighestScore");
        Debug.Log(highestScore + "/" + Score);
        if (highestScore < Score)
        {
            PlayerPrefs.SetInt("HighestScore", Score);
        }
    }
}
