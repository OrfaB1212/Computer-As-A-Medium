using UnityEngine;
using System.Collections;

public class SpawnEnemy : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject OffButton;
    public float spawnRangeX;
    public float spawnRangeY;

    public bool isSpawning = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartCoroutine(SpawnEnemyNow());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isSpawning = false;
        }
    }
    IEnumerator SpawnEnemyNow()
    {

        while(isSpawning == true)
        {
            Spawn();
            yield return new WaitForSeconds(3f);
        }
    }


    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Destroy(Instantiate(enemyPrefab, spawnPosition, Quaternion.identity), 5f);
    }
}
