using UnityEngine;
using TMPro;
using System.IO;

public class Distance : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;

    private int currentScore;
    private int bestScore;

    private string filePath;
    
    private void Awake()
    {
        filePath = Path.Combine(Application.persistentDataPath, "scoreData.json");
        LoadBestScore();
    }

    void Update()
    {
        UpdateScore();
        
    }

    void UpdateScore()
    {
        currentScore = Mathf.FloorToInt(transform.position.z);
        scoreText.text = currentScore.ToString() + "Km";

        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            bestScoreText.text = bestScore.ToString();
            SaveBestScore();
        }
    }

    void LoadBestScore()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            ScoreData data = JsonUtility.FromJson<ScoreData>(json);
            bestScore = data.bestScore;
            bestScoreText.text = bestScore.ToString();
        }
        else
        {
            bestScore = 0;
            bestScoreText.text = bestScore.ToString();
        }
    }

    void SaveBestScore()
    {
        ScoreData data = new ScoreData { bestScore = bestScore};
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(filePath, json);
    }

    [System.Serializable]
    public class ScoreData
    {
        public int bestScore;
    }
}
