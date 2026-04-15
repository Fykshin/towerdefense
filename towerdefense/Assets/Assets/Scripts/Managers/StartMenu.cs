using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class StartMenu : MonoBehaviour
{
    private static StartMenu instance;
    [SerializeField] int difficulty;

    void Awake()
    {
        #region Pas de double StartMenu
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
        #endregion
    }

    public void startGame()
    {
        int difficultyToKeep = difficulty;
        StaticData.difficulty = difficultyToKeep;
        SceneManager.LoadSceneAsync(1);
    }
}
