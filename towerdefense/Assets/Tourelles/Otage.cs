using UnityEngine;

public class Otage : PNJ
{
    private void OnTriggerEnter(Collider other)
    {
        CheckCollisionBullet(other, "Otage");
    }
}
