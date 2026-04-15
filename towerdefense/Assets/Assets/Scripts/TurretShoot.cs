using Unity.VisualScripting;
using UnityEngine;

public class TurretShoot : MonoBehaviour
{
    [SerializeField][Tooltip("The red ammo prefab")] GameObject redAmmo;
    [SerializeField][Tooltip("The green ammo prefab")] GameObject greenAmmo;
    [SerializeField][Tooltip("The Transform component which gives the bullet the correct rotation and position to get shot from")] Transform exit;

    private void Update()
    {
        // On left click, shoot a red bullet
        if (Input.GetMouseButtonDown(0))
        {
            Instantiate(redAmmo, exit.position, exit.rotation, this.transform);
        }
        // On right click, shoot a green bullet
        if (Input.GetMouseButtonDown(1))
        {
            Instantiate(greenAmmo, exit.position, exit.rotation, this.transform);
        }
    }
}
