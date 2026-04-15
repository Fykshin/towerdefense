using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class OtageAI : MonoBehaviour
{
    Transform tourelle; // The Transform component of the turret
    // Vector3 spawnPosition;
    [SerializeField][Tooltip("The speed at which the ennemies move")] float speed;
    [SerializeField][Tooltip("The range from the turret at which the hostages stop approaching")] float stopRange;
    GameObject gameManager;

    void Awake()
    {
        tourelle = GameObject.Find("Tourelle").transform;
        // spawnPosition = transform.position;
        gameManager = GameObject.Find("GameManager");
    }

    void Update()
    {
        // Move towards the turret unless too close
        Vector3 dirToTurret = (tourelle.position - transform.position);
        if (dirToTurret.magnitude > stopRange)
        {
            transform.position = Vector3.MoveTowards(transform.position, tourelle.position, speed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // If hit by a green ammo, the hostage dies, the bullet is destroyed and the score raises
        if (other.CompareTag("greenAmmo"))
        {
            Destroy(gameObject);
            Destroy(other.gameObject);
            gameManager.GetComponent<GameManager>().raiseScore(5);
        }
        // If hit by a red ammo, the bullet is destroyed and the game is over
        else if (other.CompareTag("redAmmo"))
        {
            Destroy(other.gameObject);
            gameManager.GetComponent<GameManager>().EndGame();
        }
    }
}
