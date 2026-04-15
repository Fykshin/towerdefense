using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int vie = 20;
    public int score = 0;
    public int finalscore ;


    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalscoreText;
    public UnityEngine.UI.Slider vieBarre;
    public GameObject gameOverPanel;

    void Awake()
    {
        Time.timeScale = 1f;
        instance = this;
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        vie -= damage;
        UpdateUI();

        if (vie <= 0)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        scoreText.text = "Score : " + score;
        vieBarre.value = vie;
        finalscore = score;
        finalscoreText.text = "Final Score : " + finalscore;
    }

    public void GameOver()
    {

        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Application.Quit();
    }
}