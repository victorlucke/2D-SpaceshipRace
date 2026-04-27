using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public List<GameObject> obstacles;
    public Vector3 spawnFrontPosition;
    public Vector3 spawnBackPosition;
    public float spawnSpeed;
    public bool isToSpawn;

    [SerializeField] private PlayerController player;
    private Vector3 spawnPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        player = GameObject.Find("Player").GetComponent<PlayerController>();
        isToSpawn = true;
        spawnSpeed = 1;
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (player.isMovingFoward && isToSpawn)
            StartCoroutine(SpawnObstacleFront());
        else if(!player.isMovingFoward && isToSpawn)
            StartCoroutine(SpawnObstaclesBack());
    }

    IEnumerator SpawnObstacleFront()
    {
        isToSpawn = false;

        Instantiate(obstacles[Random.Range(0, 3)], spawnFrontPosition, transform.rotation);

        yield return new WaitForSeconds(spawnSpeed);

        isToSpawn = true;
    }

    IEnumerator SpawnObstaclesBack()
    {
        isToSpawn = false;

        Instantiate(obstacles[Random.Range(0, 3)], spawnBackPosition, transform.rotation);

        yield return new WaitForSeconds(spawnSpeed);

        isToSpawn = true;
    }
}
