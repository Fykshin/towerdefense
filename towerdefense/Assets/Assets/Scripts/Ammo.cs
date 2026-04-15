using UnityEngine;

public class Ammo : MonoBehaviour
{
    [SerializeField][Tooltip("The timer before the bullet disappears")] float timer = 4f;
    Rigidbody rb; // The RigidBody of the bullet
    [SerializeField][Tooltip("The force applied to the bullet when it gets fired (affects its speed)")] float shootForce;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        // Fire the bullet
        rb.AddForce(transform.forward * Time.fixedDeltaTime * shootForce);
        transform.SetParent(null);
    }
    
    private void Update() 
    {
        #region Despawn after a timer
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Destroy(gameObject);
        }
        #endregion
    }
}