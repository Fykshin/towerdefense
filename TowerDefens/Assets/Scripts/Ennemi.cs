using UnityEngine;

public class Ennemi : MonoBehaviour
{
    public float speed = 3f;
    Transform target;

    void Start()
    {
        target = GameObject.Find("Tower").transform;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 1f)
        {
            GameManager.instance.TakeDamage(5);
            Destroy(gameObject);
        }
    }
}
