using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject ennemiPrefab;
    public GameObject otagePrefab;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 2f, 5f);
    }
    void Update()
    {

    }
    void Spawn()
    {
        int index = Random.Range(0, spawnPoints.Length);
        Transform spawn = spawnPoints[index];
        GameObject prefab;
        if (Random.value > 0.5f)
        {
            prefab = ennemiPrefab;
        }
        else
        {
            prefab = otagePrefab;
        }

        Instantiate(prefab, spawn.position, Quaternion.identity);
    }
}