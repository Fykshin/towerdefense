using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private float speedBullet;

    [SerializeField]
    private string typeBullet;
    public string TypeBullet_Getter()
    {
        return typeBullet;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.AddForce(transform.up * speedBullet);
        Destroy(gameObject, 3);
    }

}