using UnityEngine;

public class MouseFollowing : MonoBehaviour
{
    Vector3 mousePos; // The position of the mouse

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            Vector3 target = hit.point;
            transform.position = target;
        }
    }
}
