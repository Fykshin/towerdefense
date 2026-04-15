using UnityEngine;

public class TourellesGameManager : MonoBehaviour
{
    [SerializeField]
    private Transform spawnPositionsParent;
    private Transform[] spawnPositions;
    private float chronoSpawnPNJ;
    [SerializeField]
    private float timeSpawnPNJ;
    [SerializeField]
    private GameObject[] pnjPrefab;     //0 : Ennemi, 1 : Otage
    public int score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetSpawnPositions();
    }

    // Update is called once per frame
    void Update()
    {
        ChooseRandomSpawnPosition();
    }


    private void SetSpawnPositions()
    {
        spawnPositions = new Transform[spawnPositionsParent.childCount];
        for (int i = 0;i<spawnPositions.Length;i++)
        {
            spawnPositions[i] = spawnPositionsParent.GetChild(i).transform;
        }
    }

    private void ChooseRandomSpawnPosition()
    {
        chronoSpawnPNJ = chronoSpawnPNJ + Time.deltaTime;
        if(chronoSpawnPNJ > timeSpawnPNJ)
        {
            int indSpawnPos = Random.Range(0,spawnPositions.Length);
            InstantiatePNJ(indSpawnPos);
            chronoSpawnPNJ = 0;
        }
    }


    private void InstantiatePNJ(int _indSpawn)
    {
        //Choose random element between Ennemi and Otage
        int indPNJ = Random.Range(0,pnjPrefab.Length);
        GameObject myPNJ = Instantiate(pnjPrefab[indPNJ]);
        myPNJ.transform.position = spawnPositions[_indSpawn].position;
    }
}
