using System.Transactions;
using UnityEngine;

public class Canon : MonoBehaviour
{
    Transform target; // The transform of the object that the turret follows, which is tied to the mouse's position
    Vector3 dirToLook; // The direction to look at to face the targetted point
    [SerializeField][Tooltip("The speed at which the turret follows the mouse")] float speedRotTour;

    Quaternion currentRotation; // The current rotation of the cannon

    void Start()
    {
        target = GameObject.Find("TargetPoint").transform;
    }

    void Update()
    {
        #region Face the correct direction
        dirToLook = target.position - transform.position;
        currentRotation = this.transform.rotation;
        currentRotation = Quaternion.Slerp(currentRotation, Quaternion.LookRotation(dirToLook), speedRotTour * Time.deltaTime);
        currentRotation = new Quaternion(0f, currentRotation.y, 0f, currentRotation.w);
        this.transform.rotation = currentRotation;
        #endregion
    }
}
