using UnityEngine;

public class PNJ : MonoBehaviour
{
    [SerializeField]
    private float speedWalk;
    [SerializeField]
    private float maxDistanceTourelle;

    private Transform tourelleTransform;
    private Vector3 directionToWalk;

    protected TourellesGameManager gameManager;


    private void Start()
    {
        tourelleTransform = GameObject.Find("Tourelle").transform;
        gameManager = GameObject.Find("Main Camera").GetComponent<TourellesGameManager>();
    }

    void Update()
    {
        WalkToTourelle();
    }


    public void WalkToTourelle()
    {
        directionToWalk = tourelleTransform.position - transform.position;
        if(directionToWalk.magnitude < maxDistanceTourelle)
        {
            return;
        }

        transform.position = transform.position + directionToWalk.normalized * speedWalk *Time.deltaTime;
    }



    protected void CheckCollisionBullet(Collider other, string _typeBullet)
    {
        BulletScript bulletScript = other.GetComponent<BulletScript>();
        if (bulletScript == null)
        {
            return;
        }
        if (bulletScript.TypeBullet_Getter() == _typeBullet)
        {
            gameManager.score = gameManager.score + 5;
            Destroy(other.gameObject);
            Destroy(this.gameObject);
            return;
        }
        else
        {

        }
    }



}
