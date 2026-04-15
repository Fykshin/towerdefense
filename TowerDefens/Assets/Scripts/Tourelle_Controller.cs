using UnityEngine;
using UnityEngine.InputSystem;
public class Tourelle_Controller : MonoBehaviour
{

    public Transform canon;
    public Transform posTir;

    public GameObject redBullet;
    public GameObject greenBullet;

    void Update()
    {
        RotateCanon();

        if (Input.GetMouseButtonDown(0))
        {
            Shoot(redBullet);
        }

        if (Input.GetMouseButtonDown(1))
        {
            Shoot(greenBullet);
        }
    }

    void RotateCanon()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 target = ray.GetPoint(distance);
            Vector3 direction = target - canon.position;
            direction.y = 0;

            canon.rotation = Quaternion.LookRotation(direction);
        }
    }

    void Shoot(GameObject bulletPrefab)
    {
        Instantiate(bulletPrefab, posTir.position, posTir.rotation);
    }

}
