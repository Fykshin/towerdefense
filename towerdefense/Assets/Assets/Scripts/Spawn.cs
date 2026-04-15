using System.Collections;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    [SerializeField][Tooltip("A list of all the possible spawnpoints for the enemies/hostage")] GameObject[] spawnpoints;
    [SerializeField][Tooltip("The enemy prefab")] GameObject enemy;
    [SerializeField][Tooltip("The hostage prefab")] GameObject hostage;
    float timer; // A timer that defines how often the enemies and hostage are summoned
    [SerializeField] float timerValue; // The time at which the timer starts

    // Summon an enemy or an hostage at random, in one of the 8 spawnpoints.
    void summon()
    {
        timer = timerValue;
        #region Mob randomization
        GameObject selected;
        if (Random.Range(1,3) == 1)
        {
            selected = enemy;
        }
        else
        {
            selected = hostage;
        }
        #endregion
        #region Spawn Point randomization
        int rdm = Random.Range(1, spawnpoints.Length - 1);
        GameObject chosenSpawnpoint = spawnpoints[rdm];
        #endregion
        Instantiate(selected, chosenSpawnpoint.transform.position, Quaternion.identity);
    }

    void Update()
    {
        #region Summon an enemy every X seconds
        timer -= Time.deltaTime;
        if (timer < 0f)
        {
            summon();
            timer = timerValue;
        }
        #endregion
    }
}