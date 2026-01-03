using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIGameOver : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    ScoreKeeper scoreKeeper;

    private void Awake()
    {
        scoreKeeper = FindObjectOfType<ScoreKeeper>();
    }

    void Start()
    {
        if (scoreText != null && scoreKeeper != null)
        {
            scoreText.text = "You scored:\n" + scoreKeeper.GetScore().ToString();
        }
        else
        {
            Debug.LogWarning("scoreText или scoreKeeper не назначены в UIGameOver");
        }
    }
}
