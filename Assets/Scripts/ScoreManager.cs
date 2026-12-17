using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public Text scoreNumber;
    private int score;
    float timer = 0f;

    void Awake()
    {
        Instance = this;
    }

    public void AddScore()
    {
        score+=10;
        scoreNumber.text = score.ToString();
    }

    void Update()
    {
        if (timer >= 1f)
        {
            score++;
            scoreNumber.text = score.ToString();
            timer = 0f;
        }
        else
        {
            timer += Time.deltaTime;
        }
    }
}