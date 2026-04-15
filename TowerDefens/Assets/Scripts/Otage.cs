using UnityEngine;

public class Otage : MonoBehaviour
{
    public float speed = 3f;
    Transform target;

    void Start()
    {
        target = GameObject.Find("Tower").transform;
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, target.position) > 3f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target.position,
                speed * Time.deltaTime
            );
        }
    }
}
