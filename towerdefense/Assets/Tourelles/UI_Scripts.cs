using UnityEngine;
using UnityEngine.UI;

public class UI_Scripts : MonoBehaviour
{
    [SerializeField]
    private TourellesScript tourelles;

    [SerializeField]
    private TourellesGameManager gameManager;

    [SerializeField]
    private Image barreVie;

    [SerializeField]
    private Text scoreText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        barreVie.fillAmount = tourelles.GetFillAmountPvRapport();

        scoreText.text = "Score : " + gameManager.score;
    }
}
