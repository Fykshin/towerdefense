using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Composites;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    #region Variables
    private static GameManager instance;
    bool isEndGame = false; // Boolean that defines if the game has ended or not

    float score = 0f; // Float that defines the current score of the player
    float health = 20f; // Float that defines the current health of the player

    [SerializeField][Tooltip("The GameObject that contains the turret, cannon, etc.")] GameObject turret;

    [Header("UI during the game")]
    // [SerializeField] TMP_Text textHealth;
    [SerializeField][Tooltip("The GameObject that contains the health bar")] GameObject healthBar;
    [SerializeField][Tooltip("The slider that defines how full is the health bar")] Slider healthBarFill;
    [SerializeField][Tooltip("The text that indicates the score during the game")] TMP_Text textScore;

    [Header("Game Over UI")]
    [SerializeField][Tooltip("The red part of the health bar")] Image redBackground;
    [SerializeField][Tooltip("The text that says GAME OVER when the game is over")] TMP_Text textGameOver;
    [SerializeField][Tooltip("The text that indicates the score when the game is over")] TMP_Text textScoreEnd;
    [SerializeField][Tooltip("The button that allows the player to reset the game after a game over")] Button restartButton;
    [SerializeField][Tooltip("The button that allows the player to quit the game after a game over")] Button quitButton;

    // [Header("Difficulty")]

    #endregion

    void Awake() 
    {
        #region Pas de double GameManager
        if (instance == null) 
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
        #endregion
        turret.SetActive(true);
        #region UI

        #region Game over menu
        redBackground.gameObject.SetActive(false);
        textGameOver.gameObject.SetActive(false);
        textScoreEnd.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        quitButton.gameObject.SetActive(false);
        #endregion

        #region In game
        // textHealth.gameObject.SetActive(true);
        textScore.gameObject.SetActive(true);
        healthBar.gameObject.SetActive(true);
        #endregion

        #endregion
    }

    private void Update()
    {
        #region UI update
        textScore.text = "Score = " + score;
        // textHealth.text = "Health = " + health;
        healthBarFill.value = health*5/100;
        #endregion
        #region End game if health = 0
        if (health == 0)
        {
            isEndGame = true;
        }
        #endregion
        #region Game over
        if (isEndGame)
        {
            redBackground.gameObject.SetActive(true);
            textGameOver.gameObject.SetActive(true);
            textScoreEnd.gameObject.SetActive(true);
            textScoreEnd.text = textScore.text;
            restartButton.gameObject.SetActive(true);
            quitButton.gameObject.SetActive(true);
            // textHealth.gameObject.SetActive(false);
            textScore.gameObject.SetActive(false);
            healthBar.gameObject.SetActive(false);
            turret.SetActive(false);
        }
        #endregion
    }

    #region Functions
    public void takeDamage(int damage)
    {
        health -= damage;
    }

    public void EndGame()
    {
        isEndGame = true;
    }

    public void raiseScore(float raise)
    {
        score += raise;
    }

    public void restart()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void quit()
    {
        Application.Quit();
    }
    #endregion
}
