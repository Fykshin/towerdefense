using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyAI : MonoBehaviour
{
    Transform tourelle; // The Transform component of the turret
    // Vector3 spawnPosition;
    [SerializeField][Tooltip("The speed at which the ennemies move")] float speed;
    [SerializeField][Tooltip("The range from the turret at which the ennemies die")] float deathRange;
    GameObject gameManager;

    void Awake()
    {
        tourelle = GameObject.Find("Tourelle").transform;
        // spawnPosition = transform.position;
        gameManager = GameObject.Find("GameManager");
    }

    void Update()
    {
        // Move towards the turret
        transform.position = Vector3.MoveTowards(transform.position, tourelle.position, speed * Time.deltaTime);
        #region Death
        if (Mathf.Abs(this.transform.position.x) <= deathRange && Mathf.Abs(this.transform.position.z) <= deathRange)
        {
            Debug.Log(this.transform.position.x + ", " + this.transform.position.z);
            Debug.Log("allo selem");
            Destroy(this.gameObject);
            gameManager.GetComponent<GameManager>().takeDamage(5);
        }
        #endregion
    }

    private void OnTriggerEnter(Collider other)
    {
        // If hit by a red ammo, the ennemy dies, the bullet is destroyed and the score raises
        if (other.CompareTag("redAmmo"))
        {
            Destroy(gameObject);
            Destroy(other.gameObject);
            gameManager.GetComponent<GameManager>().raiseScore(5);
        }
        // If hit by a green ammo, the bullet is destroyed and the game is over
        else if (other.CompareTag("greenAmmo"))
        {
            Destroy(other.gameObject);
            gameManager.GetComponent<GameManager>().EndGame();
        }
    }
}
