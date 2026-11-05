using System.Collections;
using UnityEngine;

public class SpawnScript : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject[] enemies;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StartSpawning());
    }




    IEnumerator StartSpawning()
    {
        yield return new WaitForSeconds(4f);

        for(int i=0 ; i < 3 ; i++)
        {
            Instantiate(enemies[i], spawnPoints[i].position, Quaternion.identity);
        }
        StartCoroutine(StartSpawning());
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
