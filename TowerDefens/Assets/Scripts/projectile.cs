using UnityEngine;

public class projectile : MonoBehaviour
{
    public float speed = 15f;
    public string projectileColor; // "Red" ou "Green"
    public Rigidbody rb;

    void Start()
    {
        //GetComponent<Rigidbody>().linearVelocity= transform.forward * speed;
        rb.AddForce(transform.up * speed);
        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ennemi") && projectileColor == "Red")
        {
            GameManager.instance.AddScore(5);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Otage") && projectileColor == "Green")
        {
            GameManager.instance.AddScore(5);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Ennemi") || other.CompareTag("Otage"))
        {
            GameManager.instance.GameOver();
        }
    }
}
