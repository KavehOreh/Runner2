using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnGrounds : MonoBehaviour
{
    public GameObject[] grounds;
    private List<GameObject> groundsList = new List<GameObject>();
    private float spawnPos = 0;
    private float groundLength = 100;

    public Transform player;
    private int startGround = 6;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for ( int i = 0; i < startGround; i++ )
        {
            Spawn(Random.Range(0, grounds.Length));
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.position.z - 100 > spawnPos - ( startGround * groundLength))
        {
            Spawn(Random.Range(0, grounds.Length));
            DestroyGrounds();

        }
        
    }

    void Spawn(int index)
    {
        GameObject nextGround = Instantiate(grounds[index], transform.forward * spawnPos, transform.rotation);
        groundsList.Add(nextGround);
        spawnPos += groundLength;
    }

    void DestroyGrounds()
    {
        Destroy(groundsList[0]);
        groundsList.RemoveAt(0);
    }
}   
