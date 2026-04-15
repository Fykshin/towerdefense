using UnityEngine;

public class Ennemi : PNJ
{
    private void OnTriggerEnter(Collider other)
    {
        CheckCollisionBullet(other, "Ennemi");
        CheckCollisionTourelle(other);

    }


    private void CheckCollisionTourelle(Collider other)
    {
        TourellesScript tourellesScript = other.GetComponent<TourellesScript>();
        if(tourellesScript == null)
        {
            return;
        }

        tourellesScript.AddPv(-5);
        Destroy(gameObject);
    }
}
