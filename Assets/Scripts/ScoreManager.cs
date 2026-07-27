using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    private AudioSource audioSource;

    public int score = 0;

    public TextMeshProUGUI scoreText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateScoreUI();
        audioSource = GetComponent<AudioSource>();
    }

    public void AddScore(int amount)
    {
        score += amount;

        UpdateScoreUI();
        audioSource.Play();

        Debug.Log("Score: " + score);
    }

    void UpdateScoreUI()
    {
        scoreText.text = score.ToString();
    }
}